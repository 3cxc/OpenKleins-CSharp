using Microsoft.Extensions.Hosting;
using OpenKleins.Server.Model.Logging;
using System.Diagnostics;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// 服务端进程生命周期服务
    /// </summary>
    internal sealed class ServersManagementService : BackgroundService
    {
        private readonly IHostApplicationLifetime lifetime;
        private readonly StatusService status;
        private readonly CommandService commands;
        private readonly LiteNetLibServerService network;
        private readonly ServerLoadingProgressService progress;

        public ServersManagementService(
            IHostApplicationLifetime lifetime,
            StatusService status,
            CommandService commands,
            LiteNetLibServerService network,
            ServerLoadingProgressService progress)
        {
            this.lifetime = lifetime;
            this.status = status;
            this.commands = commands;
            this.network = network;
            this.progress = progress;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                Run(stoppingToken);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Log.PrintErr("[BootStartup] Server startup failed: ", ex);
                lifetime.StopApplication();
            }
            finally
            {
                Cleanup();
            }

            return Task.CompletedTask;
        }

        private void Run(CancellationToken stoppingToken)
        {
            if (!network.IsListening)
                throw new InvalidOperationException("Network listener has not been started yet.");
            if (!status.TryStart())
                throw new InvalidOperationException("The server status cannot enter Starting.");

            progress.Report("Starting server", 0.8f);
            status.MarkRunning();

            var elapsed = (DateTime.UtcNow - Program.StartTime).TotalSeconds;
            Log.Print($"[BootStartup] Server startup completed in {elapsed:F2}s.\n");

            var stopwatch = Stopwatch.StartNew();
            long lastTick = stopwatch.ElapsedTicks;

            while (!stoppingToken.IsCancellationRequested)
            {
                long now = stopwatch.ElapsedTicks;
                double delta = (now - lastTick) / (double)Stopwatch.Frequency;
                lastTick = now;
                network.PollEvents();
                commands.ProcessQueue();

                Thread.Sleep(1);
            }
        }

        private void Cleanup()
        {
            Log.Print("[BootStartup] Stopping the server...");
            lifetime.StopApplication();
        }
    }
}

