using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace OpenKleins.Patcher.Modules
{
    /// <summary>
    /// 游戏业务消息与服务端之间的桥
    /// </summary>
    internal sealed class GameBridge : IDisposable
    {
        private readonly string host;
        private readonly int port;
        private readonly Action<string> log;
        private readonly ManualResetEventSlim ready = new ManualResetEventSlim(false);
        private readonly ManualResetEventSlim reconnectRequested = new ManualResetEventSlim(false);
        private readonly ConcurrentDictionary<long, CallbackLease> leases = new ConcurrentDictionary<long, CallbackLease>();
        private NetworkClient? link;
        private Thread? worker;
        private long nextLeaseId;
        private volatile bool running;

        public GameBridge(string host, int port, Action<string> log)
        {
            this.host = host;
            this.port = port;
            this.log = log;
        }

        public bool IsReady
        {
            get
            {
                var current = link;
                return ready.IsSet && current != null && current.IsConnected;
            }
        }

        public Func<bool>? BeforeLogin { get; set; }

        public Action? LoginHandled { get; set; }

        public void Start()
        {
            running = true;
            worker = new Thread(ConnectLoop)
            {
                IsBackground = true,
                Name = "OpenKleins.GameBridge"
            };
            worker.Start();
        }

        public bool SendConfigSnapshot(ConfigSnapshot snapshot)
        {
            var current = link;
            if (current == null || !current.IsConnected)
            {
                return false;
            }

            try
            {
                current.Send(new ConfigSnapshotPacket { Snapshot = snapshot });
                return true;
            }
            catch (Exception ex)
            {
                log("config snapshot send failed, " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 接受业务请求并立即返回 请求在后台线程完成后回到主线程回调
        /// </summary>
        public bool TryHandle(uint cmdId, byte[] body, Network.CMsgDelegate? callback, uint seqId, out uint result)
        {
            result = seqId == 0 ? 1u : seqId;
            if (!running)
            {
                return false;
            }

            if (!MainThreadDispatcher.IsRunning && !MainThreadDispatcher.Start(log))
            {
                log("main thread dispatcher is not available");
                return false;
            }

            var lease = callback == null
                ? null
                : new CallbackLease(Interlocked.Increment(ref nextLeaseId), callback);
            if (lease != null)
            {
                leases[lease.Id] = lease;
            }

            var sequence = result;
            ThreadPool.QueueUserWorkItem(_ => HandleAsync(cmdId, body, lease, sequence));
            return true;
        }

        private void HandleAsync(uint cmdId, byte[] body, CallbackLease? lease, uint sequence)
        {
            try
            {
                if (!ready.Wait(5000))
                {
                    log("game bridge not ready, cmd=" + cmdId);
                    RequestReconnect();
                    PostCallback(lease, cmdId + 1, sequence, Array.Empty<byte>());
                    return;
                }

                var current = link;
                if (current == null || !current.IsConnected)
                {
                    log("game bridge link is not connected, cmd=" + cmdId);
                    RequestReconnect();
                    PostCallback(lease, cmdId + 1, sequence, Array.Empty<byte>());
                    return;
                }

                if (cmdId == 1001)
                {
                    RunOnMainThread(() =>
                    {
                        try
                        {
                            BeforeLogin?.Invoke();
                        }
                        catch (Exception ex)
                        {
                            log("config export before login failed, " + ex.Message);
                        }
                    });
                }

                var response = current.HandleGameAsync(
                    (int)cmdId,
                    (int)sequence,
                    body,
                    CancellationToken.None).GetAwaiter().GetResult();

                PostCallback(lease, (uint)response.Command, (uint)response.Sequence, response.Body);
                if (cmdId == 1001)
                {
                    QueueOnMainThread(() =>
                    {
                        try
                        {
                            LoginHandled?.Invoke();
                        }
                        catch (Exception ex)
                        {
                            log("login handling failed, " + ex.Message);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                log("game bridge failed, cmd=" + cmdId + ", " + ex.Message);
                RequestReconnect();
                PostCallback(lease, cmdId + 1, sequence, Array.Empty<byte>());
            }
        }

        private void RunOnMainThread(Action action)
        {
            var done = new ManualResetEventSlim(false);
            if (!MainThreadDispatcher.Post(() =>
            {
                try
                {
                    action();
                }
                finally
                {
                    done.Set();
                }
            }))
            {
                done.Dispose();
                return;
            }

            done.Wait(30000);
            done.Dispose();
        }

        private void QueueOnMainThread(Action action)
        {
            if (!MainThreadDispatcher.Post(action))
            {
                log("main thread dispatch skipped");
            }
        }

        private void PostCallback(CallbackLease? lease, uint command, uint sequence, byte[] body)
        {
            if (lease == null)
            {
                return;
            }

            if (!MainThreadDispatcher.Post(() => InvokeCallback(lease, command, sequence, body)))
            {
                ReleaseLease(lease);
            }
        }

        private void InvokeCallback(CallbackLease lease, uint command, uint sequence, byte[] body)
        {
            try
            {
                if (!running || lease.IsReleased)
                {
                    return;
                }

                var callback = lease.Target as Network.CMsgDelegate;
                if (callback == null)
                {
                    return;
                }

                callback.Invoke(command, sequence, cs.EnmRetCode.SUCCESS, ToMemoryStream(body));
            }
            catch (Exception ex)
            {
                log("deferred game callback failed, cmd=" + command + ", " + ex.Message);
            }
            finally
            {
                ReleaseLease(lease);
            }
        }

        private static Il2CppSystem.IO.MemoryStream ToMemoryStream(byte[] body)
        {
            var stream = new Il2CppSystem.IO.MemoryStream();
            if (body.Length > 0)
            {
                stream.Write(body, 0, body.Length);
            }

            return stream;
        }

        private void RequestReconnect()
        {
            ready.Reset();
            reconnectRequested.Set();
        }

        private void ReleaseLease(CallbackLease lease)
        {
            leases.TryRemove(lease.Id, out _);
            lease.Release();
        }

        public void Dispose()
        {
            running = false;
            ready.Set();
            reconnectRequested.Set();
            try
            {
                link?.Dispose();
            }
            catch (Exception)
            {
            }

            link = null;
            if (worker != null && worker != Thread.CurrentThread)
            {
                try
                {
                    worker.Join(2000);
                }
                catch (Exception)
                {
                }
            }

            foreach (var pair in leases)
            {
                pair.Value.Release();
            }

            leases.Clear();
        }

        private void ConnectLoop()
        {
            while (running)
            {
                NetworkClient? candidate = null;
                var disconnected = new ManualResetEventSlim(false);
                try
                {
                    candidate = new NetworkClient();
                    candidate.Disconnected += () =>
                    {
                        log("game bridge disconnected");
                        ready.Reset();
                        disconnected.Set();
                    };
                    candidate.Connect(host, port, 5000);
                    link = candidate;
                    reconnectRequested.Reset();
                    ready.Set();
                    log("game bridge connected to " + host + ":" + port);

                    var signal = WaitHandle.WaitAny(new WaitHandle[]
                    {
                        disconnected.WaitHandle,
                        reconnectRequested.WaitHandle
                    });
                    log(signal == 0 ? "game bridge disconnected" : "game bridge reconnect requested");
                }
                catch (Exception ex)
                {
                    log("game bridge connect failed, " + ex.Message);
                }
                finally
                {
                    ready.Reset();
                    if (ReferenceEquals(link, candidate))
                    {
                        link = null;
                    }

                    try
                    {
                        candidate?.Dispose();
                    }
                    catch (Exception)
                    {
                    }

                    disconnected.Dispose();
                }

                if (running)
                {
                    Thread.Sleep(1000);
                }
            }
        }

        private sealed class CallbackLease
        {
            private readonly GCHandle handle;
            private int released;

            public CallbackLease(long id, Network.CMsgDelegate callback)
            {
                Id = id;
                handle = GCHandle.Alloc(callback, GCHandleType.Normal);
            }

            public long Id { get; }

            public bool IsReleased
            {
                get { return Volatile.Read(ref released) != 0; }
            }

            public object? Target
            {
                get
                {
                    lock (this)
                    {
                        return released != 0 || !handle.IsAllocated ? null : handle.Target;
                    }
                }
            }

            public void Release()
            {
                lock (this)
                {
                    if (Interlocked.Exchange(ref released, 1) == 0 && handle.IsAllocated)
                    {
                        handle.Free();
                    }
                }
            }
        }
    }
}
