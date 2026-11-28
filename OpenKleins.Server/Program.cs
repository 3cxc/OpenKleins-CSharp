using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenKleins.Server.Model.Configuration.Launch;
using OpenKleins.Server.Model.Logging;
using OpenKleins.Server.Service;
using OpenKleins.Server.Service.Core;

namespace OpenKleins.Server
{
    internal static class Program
    {
        public static DateTime StartTime;

        private static async Task Main(string[] args)
        {
            ServerLaunchOptions options;
            try
            {
                options = ServerLaunchOptions.Parse(args);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                Console.Error.WriteLine(ServerLaunchOptions.Usage);
                Environment.ExitCode = 2;
                return;
            }

            if (options.ShowHelp)
            {
                Console.WriteLine(ServerLaunchOptions.Usage);
                return;
            }

            StartTime = DateTime.UtcNow;

            Log.Writer = new ServerLogWriter();

            Log.Print($"[BootStartup] Runtime: {Environment.Version} ({(Environment.Is64BitProcess ? "x64" : "x86")}), Host: {Environment.OSVersion}");
            Log.Print($"[BootStartup] Data directory: {options.DataDirectory}");
            Log.Print($"[BootStartup] Game Channel: {options.Channel}");

            var lifetime = new ServerApplicationLifetime();
            var services = new ServiceCollection();
            services.AddSingleton(options);
            services.AddSingleton<IHostApplicationLifetime>(lifetime);
            services.AddSingleton<StatusService>(_ => new StatusService());
            services.AddSingleton<ServerLoadingProgressService>(_ => new ServerLoadingProgressService());
            services.AddSingleton<SaveService>(sp => new(
                sp.GetRequiredService<ServerLaunchOptions>()));
            services.AddSingleton<GameResourceLoaderService>(sp => new(
                sp.GetRequiredService<ServerLaunchOptions>()));
            services.AddSingleton<PacketRegistryService>(sp => new(
                sp.GetRequiredService<SaveService>(),
                sp.GetRequiredService<GameResourceLoaderService>(),
                sp.GetRequiredService<StatusService>(),
                () => sp.GetRequiredService<LiteNetLibServerService>()));
            services.AddSingleton<LiteNetLibServerService>(sp => new(
                sp.GetRequiredService<ServerLaunchOptions>(),
                sp.GetRequiredService<PacketRegistryService>(),
                sp.GetRequiredService<StatusService>()));
            services.AddSingleton<CommandService>(sp => new(
                sp.GetRequiredService<StatusService>(),
                sp.GetRequiredService<SaveService>(),
                sp.GetRequiredService<IHostApplicationLifetime>()));
            services.AddSingleton<ConsoleInputService>(sp => new(sp.GetRequiredService<CommandService>()));
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<StatusService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<ServerLoadingProgressService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<SaveService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<GameResourceLoaderService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<PacketRegistryService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<LiteNetLibServerService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<CommandService>());
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<ConsoleInputService>());
            services.AddSingleton<ServersManagementService>(sp => new(
                sp.GetRequiredService<IHostApplicationLifetime>(),
                sp.GetRequiredService<StatusService>(),
                sp.GetRequiredService<CommandService>(),
                sp.GetRequiredService<LiteNetLibServerService>(),
                sp.GetRequiredService<ServerLoadingProgressService>()));
            services.AddSingleton<IHostedService>(sp => sp.GetRequiredService<ServersManagementService>());
            var provider = services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateOnBuild = false,
                ValidateScopes = false
            });
            var serverHost = new ServerHost(
                provider,
                lifetime,
                provider.GetServices<IHostedService>());

            Console.CancelKeyPress += (_, args) =>
            {
                args.Cancel = true;
                lifetime.StopApplication();
            };

            try
            {
                await serverHost.StartAsync(CancellationToken.None).ConfigureAwait(false);
                await Task.Delay(Timeout.InfiniteTimeSpan, lifetime.ApplicationStopping).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Log.PrintErr(ex.ToString());
            }

            await serverHost.StopAsync(CancellationToken.None).ConfigureAwait(false);
            serverHost.Dispose();
        }
    }
}



