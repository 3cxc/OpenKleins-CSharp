using Microsoft.Extensions.Hosting;

namespace OpenKleins.Server.Service.Core
{
    /// <summary>
    /// NativeAOT 下替换 Host 内部的 ApplicationLifetime, 避免反射构造内部类型
    /// </summary>
    internal sealed class ServerApplicationLifetime : IHostApplicationLifetime, IDisposable
    {
        private readonly CancellationTokenSource _started = new();
        private readonly CancellationTokenSource _stopping = new();
        private readonly CancellationTokenSource _stopped = new();
        private int _stopRequested;

        public CancellationToken ApplicationStarted => _started.Token;
        public CancellationToken ApplicationStopping => _stopping.Token;
        public CancellationToken ApplicationStopped => _stopped.Token;

        public void NotifyStarted()
        {
            if (!_started.IsCancellationRequested)
                _started.Cancel();
        }

        public void StopApplication()
        {
            if (Interlocked.Exchange(ref _stopRequested, 1) != 0)
                return;

            if (!_stopping.IsCancellationRequested)
                _stopping.Cancel();
            if (!_stopped.IsCancellationRequested)
                _stopped.Cancel();
        }

        public void Dispose()
        {
            _started.Dispose();
            _stopping.Dispose();
            _stopped.Dispose();
        }
    }
}





