using Microsoft.Extensions.Hosting;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// 控制台输入服务
    /// </summary>
    internal sealed class ConsoleInputService : BackgroundService
    {
        private readonly CommandService _commands;

        public ConsoleInputService(CommandService commands)
        {
            _commands = commands;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (Console.IsInputRedirected)
                return Task.CompletedTask;

            var reader = new Thread(() => ReadLoop(stoppingToken))
            {
                IsBackground = true,
                Name = "ConsoleInput"
            };
            reader.Start();

            return Task.CompletedTask;
        }

        private void ReadLoop(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                string? line = Console.ReadLine();
                if (line is null)
                    break;

                if (stoppingToken.IsCancellationRequested)
                    break;
                line = line.Trim();
                if (line.Length > 0)
                    _commands.Enqueue(line);
            }
        }
    }
}



