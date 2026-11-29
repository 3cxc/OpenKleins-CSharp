using Microsoft.Extensions.Hosting;
using OpenKleins.Server.Model.Logging;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// 服务端运行状态
    /// </summary>
    internal enum ServerState
    {
        Stopped,
        Starting,
        Running,
        Stopping
    }

    /// <summary>
    /// 服务端运行状态和生命周期
    /// </summary>
    internal sealed class StatusService : IHostedLifecycleService
    {
        private readonly object gate = new object();
        private ServerState state = ServerState.Stopped;
        private int connectedPeers;
        private long lastSaveAt;

        public DateTimeOffset StartedAt { get; } = DateTimeOffset.UtcNow;

        public ServerState State
        {
            get
            {
                lock (gate)
                {
                    return state;
                }
            }
        }

        public bool HasSession
        {
            get { return Volatile.Read(ref connectedPeers) > 0; }
        }

        public DateTimeOffset? LastSaveAt
        {
            get
            {
                var value = Interlocked.Read(ref lastSaveAt);
                return value == 0 ? null : DateTimeOffset.FromUnixTimeSeconds(value);
            }
        }

        public bool TryStart()
        {
            lock (gate)
            {
                if (state != ServerState.Stopped)
                {
                    return false;
                }
                state = ServerState.Starting;
                return true;
            }
        }

        public void MarkRunning()
        {
            lock (gate)
            {
                state = ServerState.Running;
            }
        }

        public void MarkStopping()
        {
            lock (gate)
            {
                state = ServerState.Stopping;
            }
        }

        public void MarkStopped()
        {
            lock (gate)
            {
                state = ServerState.Stopped;
            }
        }

        public void PeerConnected()
        {
            Interlocked.Increment(ref connectedPeers);
        }

        public void PeerDisconnected()
        {
            Interlocked.Decrement(ref connectedPeers);
        }

        public void MarkSaved()
        {
            Interlocked.Exchange(ref lastSaveAt, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        }

        public string GetSummary()
        {
            var uptime = DateTimeOffset.UtcNow - StartedAt;
            var lastSave = LastSaveAt;
            var saveText = lastSave.HasValue ? lastSave.Value.ToString("HH:mm:ss") : "never";
            return "uptime " + uptime.ToString(@"hh\:mm\:ss") + ", peer connected: " + HasSession + ", last save " + saveText;
        }

        public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StartingAsync(CancellationToken cancellationToken)
        {
            Log.Print("[BootStartup] Server is starting...");
            return Task.CompletedTask;
        }

        public Task StartedAsync(CancellationToken cancellationToken)
        {
            Log.Print("[BootStartup] Server is finishing up.");
            return Task.CompletedTask;
        }

        public Task StoppingAsync(CancellationToken cancellationToken)
        {
            MarkStopping();
            return Task.CompletedTask;
        }

        public Task StoppedAsync(CancellationToken cancellationToken)
        {
            MarkStopped();
            return Task.CompletedTask;
        }
    }
}

