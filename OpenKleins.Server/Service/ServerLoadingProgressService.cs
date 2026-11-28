using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace OpenKleins.Server.Service
{
    internal sealed record ServerLoadingProgressUpdate(string Stage, float Progress);

    /// <summary>
    /// 服务端加载进度
    /// </summary>
    internal sealed class ServerLoadingProgressService : IHostedLifecycleService
    {
        private readonly Channel<ServerLoadingProgressUpdate> _progress = Channel.CreateBounded<ServerLoadingProgressUpdate>(
            new BoundedChannelOptions(16) { FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true });

        public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StartingAsync(CancellationToken cancellationToken)
        {
            Report("Initializing server", 0f);
            return Task.CompletedTask;
        }

        public Task StartedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StoppingAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StoppedAsync(CancellationToken cancellationToken)
        {
            _progress.Writer.TryComplete();
            return Task.CompletedTask;
        }

        public void Report(string stage, float progress)
        {
            _progress.Writer.TryWrite(new ServerLoadingProgressUpdate(stage, Math.Clamp(progress, 0f, 1f)));
        }

        public IAsyncEnumerable<ServerLoadingProgressUpdate> ReadAllAsync(CancellationToken cancellationToken)
            => _progress.Reader.ReadAllAsync(cancellationToken);
    }
}
