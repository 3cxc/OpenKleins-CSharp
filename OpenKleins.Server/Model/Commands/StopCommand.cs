using Microsoft.Extensions.Hosting;
using OpenKleins.Server.Model.Commands.Abstract;

namespace OpenKleins.Server.Model.Commands
{
    /// <summary>
    /// 停止服务器
    /// </summary>
    internal sealed class StopCommand : Command
    {
        private readonly IHostApplicationLifetime _lifetime;

        internal StopCommand(IHostApplicationLifetime lifetime)
        {
            _lifetime = lifetime;
        }

        public override string Name => "stop";

        public override string Description => "Shutdown the server.";

        public override string[] Aliases => ["shutdown", "exit", "quit"];

        public override void Execute(string[] args)
        {
            _lifetime.StopApplication();
        }
    }
}

