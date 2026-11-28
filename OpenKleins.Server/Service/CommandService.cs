using Microsoft.Extensions.Hosting;
using OpenKleins.Server.Model.Commands;
using OpenKleins.Server.Model.Commands.Processor;
using OpenKleins.Server.Model.Logging;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// 控制台命令服务
    /// </summary>
    internal sealed class CommandService : IHostedService
    {
        private readonly CommandHandler handler = new CommandHandler();
        private readonly StatusService _status;
        private readonly SaveService _saves;
        private readonly IHostApplicationLifetime _lifetime;


        public CommandService(StatusService status, SaveService saves, IHostApplicationLifetime lifetime)
        {
            _status = status;
            _saves = saves;
            _lifetime = lifetime;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            handler.Register(new StatusCommand(_status));
            handler.Register(new SaveCommand(_saves, _status));
            handler.Register(new ActivityCommand(_saves));
            handler.Register(new StopCommand(_lifetime));
            handler.Register(new HelpCommand(handler));

            Log.Print("[CommandHandler] Starting command processor...");
            Log.Print($"Registered {handler.GetAllCommands().Count()} command(s).");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public void Enqueue(string line) => handler.Enqueue(line);
        public void ProcessQueue() => handler.ProcessQueue();
    }
}
