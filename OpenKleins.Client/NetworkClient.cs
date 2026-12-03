using LiteNetLib;
using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Packets.Processor;
using OpenKleins.Model;
using OpenKleins.Model.Packets.Abstract;
using OpenKleins.Model.Serialization;
using System.Collections.Concurrent;

namespace OpenKleins.Client
{
    /// <summary>
    /// LiteNetLib 客户端
    /// </summary>
    public sealed class NetworkClient : IDisposable
    {
        private readonly EventBasedNetListener listener;
        private readonly NetManager net;
        private readonly ConcurrentDictionary<Type, ConcurrentQueue<TaskCompletionSource<Packet>>> pending =
            new ConcurrentDictionary<Type, ConcurrentQueue<TaskCompletionSource<Packet>>>();

        private readonly Thread pollThread;
        private readonly TaskCompletionSource<bool> connected =
            new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly PacketHandler gameHandler;
        private readonly ClientPacketSession gameSession;

        private NetPeer? peer;
        private volatile bool running;

        public NetworkClient()
        {
            gameSession = new ClientPacketSession(this);
            gameHandler = PacketHandler.Discover(gameSession);

            listener = new EventBasedNetListener();
            net = new NetManager(listener)
            {
                AutoRecycle = true,
                UnsyncedEvents = false,
                UpdateTime = 15
            };

            listener.PeerConnectedEvent += OnPeerConnected;
            listener.PeerDisconnectedEvent += OnPeerDisconnected;
            listener.NetworkReceiveEvent += OnNetworkReceive;
            listener.NetworkErrorEvent += OnNetworkError;

            running = true;
            pollThread = new Thread(PollLoop)
            {
                IsBackground = true,
                Name = "OpenKleins.NetworkClient"
            };
            pollThread.Start();
        }

        public event Action<Packet>? PushReceived;

        public event Action? Disconnected;

        /// <summary>
        /// 当前游戏构建标识
        /// </summary>
        public string GameBuild { get; set; } = string.Empty;

        public HelloResponsePacket? Hello
        {
            get { return gameSession.Hello; }
        }

        public Task<HelloResponsePacket> EnsureHelloAsync(CancellationToken token)
        {
            return gameSession.EnsureHelloAsync(token);
        }

        public bool IsConnected
        {
            get
            {
                var current = peer;
                return current != null && current.ConnectionState == ConnectionState.Connected;
            }
        }

        /// <summary>
        /// 建立到服务器的连接
        /// </summary>
        public void Connect(string host, int port, int timeoutMilliseconds)
        {
            if (!net.Start())
            {
                throw new InvalidOperationException("cannot start udp client");
            }

            peer = net.Connect(host, port, ProtocolInfo.ProjectName);
            if (peer == null)
            {
                throw new InvalidOperationException("cannot create peer");
            }

            if (!connected.Task.Wait(timeoutMilliseconds))
            {
                throw new TimeoutException("connect timeout");
            }
        }

        /// <summary>
        /// 发送一个不需要等待回包的数据包
        /// </summary>
        public void Send(Packet packet)
        {
            var current = peer;
            if (current == null || current.ConnectionState != ConnectionState.Connected)
            {
                throw new InvalidOperationException("not connected");
            }

            current.Send(PacketSerializer.Serialize(packet), DeliveryMethod.ReliableOrdered);
        }

        /// <summary>
        /// 发送请求并等待指定类型的响应包
        /// </summary>
        public async Task<T> RequestAsync<T>(Packet request, TimeSpan timeout, CancellationToken token) where T : Packet
        {
            var completion = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);
            var responseType = typeof(T);
            var queue = pending.GetOrAdd(responseType, _ => new ConcurrentQueue<TaskCompletionSource<Packet>>());
            queue.Enqueue(completion);
            try
            {
                Send(request);
                var delay = Task.Delay(timeout, token);
                var finished = await Task.WhenAny(completion.Task, delay).ConfigureAwait(false);
                if (finished != completion.Task)
                {
                    token.ThrowIfCancellationRequested();
                    throw new TimeoutException("request timeout, response=" + responseType.Name);
                }

                return (T)await completion.Task.ConfigureAwait(false);
            }
            finally
            {
                completion.TrySetCanceled();
                if (queue.IsEmpty)
                {
                    pending.TryRemove(responseType, out _);
                }
            }
        }

        /// <summary>
        /// 处理一条游戏业务命令
        /// </summary>
        public async Task<GameCommandPacket> HandleGameAsync(
            int command,
            int sequence,
            byte[] body,
            CancellationToken token)
        {
            var packet = new GameCommandPacket(command, sequence, body);
            var response = gameHandler.HandleAsync(packet, token);
            var timeout = Task.Delay(TimeSpan.FromSeconds(15), token);
            var finished = await Task.WhenAny(response, timeout).ConfigureAwait(false);
            if (finished != response)
            {
                token.ThrowIfCancellationRequested();
                throw new TimeoutException("game packet timeout, command=" + command);
            }

            return await response.ConfigureAwait(false);
        }

        /// <summary>
        /// 停止轮询线程并关闭客户端
        /// </summary>
        public void Dispose()
        {
            running = false;
            try
            {
                net.Stop();
            }
            catch (Exception)
            {
            }

            pollThread.Join(500);
            connected.TrySetCanceled();
            foreach (var pair in pending)
            {
                foreach (var completion in pair.Value)
                {
                    completion.TrySetCanceled();
                }
            }

            pending.Clear();
        }

        private void PollLoop()
        {
            while (running)
            {
                try
                {
                    net.PollEvents();
                }
                catch (Exception)
                {
                }

                Thread.Sleep(10);
            }
        }

        private void OnPeerConnected(NetPeer newPeer)
        {
            peer = newPeer;
            connected.TrySetResult(true);
        }

        private void OnPeerDisconnected(NetPeer oldPeer, DisconnectInfo info)
        {
            peer = null;
            connected.TrySetResult(false);
            var handler = Disconnected;
            if (handler != null)
            {
                handler();
            }

            foreach (var pair in pending)
            {
                foreach (var completion in pair.Value)
                {
                    completion.TrySetException(new InvalidOperationException("peer disconnected, " + info.Reason));
                }
            }
        }

        private void OnNetworkReceive(NetPeer fromPeer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            var bytes = reader.GetRemainingBytes();
            try
            {
                var packet = PacketSerializer.Deserialize(bytes);
                if (pending.TryGetValue(packet.GetType(), out var queue))
                {
                    while (queue.TryDequeue(out var completion))
                    {
                        if (completion.TrySetResult(packet))
                        {
                            return;
                        }
                    }
                }

                if (packet is ErrorPacket error)
                {
                    foreach (var pair in pending)
                    {
                        while (pair.Value.TryDequeue(out var item))
                        {
                            item.TrySetException(new InvalidOperationException("server error " + error.Code + ", " + error.Message));
                        }
                    }

                    return;
                }

                var handler = PushReceived;
                if (handler != null)
                {
                    handler(packet);
                }
            }
            catch (Exception ex)
            {
                foreach (var pair in pending)
                {
                    while (pair.Value.TryDequeue(out var item))
                    {
                        item.TrySetException(ex);
                    }
                }
            }
        }

        private void OnNetworkError(System.Net.IPEndPoint endpoint, System.Net.Sockets.SocketError socketError)
        {
            connected.TrySetException(new InvalidOperationException("socket error, " + socketError));
        }
    }
}
