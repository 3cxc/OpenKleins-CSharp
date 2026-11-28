using Microsoft.Extensions.Hosting;

namespace OpenKleins.Server.Service.Core
{
    /// <summary>
    /// NativeAOT 下的 IHost 实现，避免 HostBuilder 通过反射创建内部类型
    /// </summary>
    internal sealed class ServerHost : IHost
    {
        private readonly IHostApplicationLifetime _lifetime;
        private readonly IReadOnlyList<IHostedService> _hostedServices;
        private int started;

        public ServerHost(
            IServiceProvider services,
            IHostApplicationLifetime lifetime,
            IEnumerable<IHostedService> hostedServices)
        {
            Services = services;
            _lifetime = lifetime;
            _hostedServices = hostedServices.ToArray();
        }

        public IServiceProvider Services { get; }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (Interlocked.Exchange(ref started, 1) != 0)
            {
                return;
            }

            foreach (var service in _hostedServices)
            {
                if (service is IHostedLifecycleService lifecycle)
                    await lifecycle.StartingAsync(cancellationToken);
            }

            foreach (var service in _hostedServices)
            {
                if (service is ServersManagementService)
                {
                    _ = Task.Run(() => service.StartAsync(cancellationToken));
                    continue;
                }

                await service.StartAsync(cancellationToken);
            }

            foreach (var service in _hostedServices)
            {
                if (service is IHostedLifecycleService lifecycle)
                    await lifecycle.StartedAsync(cancellationToken);
            }

            if (_lifetime is ServerApplicationLifetime lifetime)
                lifetime.NotifyStarted();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            foreach (var service in _hostedServices)
            {
                if (service is IHostedLifecycleService lifecycle)
                    await lifecycle.StoppingAsync(cancellationToken);
            }

            for (int i = _hostedServices.Count - 1; i >= 0; i--)
                await _hostedServices[i].StopAsync(cancellationToken);

            for (int i = _hostedServices.Count - 1; i >= 0; i--)
            {
                if (_hostedServices[i] is IHostedLifecycleService lifecycle)
                    await lifecycle.StoppedAsync(cancellationToken);
            }

            if (_lifetime is ServerApplicationLifetime lifetime)
                lifetime.StopApplication();
        }

        public void Dispose()
        {
            if (Services is IDisposable disposable)
                disposable.Dispose();
        }
    }
}






