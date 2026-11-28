using OpenKleins.Server.Model.Commands.Abstract;
using OpenKleins.Server.Model.Commands.Processor;
using OpenKleins.Server.Model.Logging;

namespace OpenKleins.Server.Model.Commands
{
    /// <summary>
    /// 列出可用命令
    /// </summary>
    internal sealed class HelpCommand : Command
    {
        private readonly CommandHandler handler;

        public HelpCommand(CommandHandler handler)
        {
            this.handler = handler;
        }

        public override string Name => "help";

        public override string Description => "Show this help.";

        public override string[] Aliases => ["?"];

        public override void Execute(string[] args)
        {
            var commands = handler.GetAllCommands();
            Log.Print($"Available commands:");
            foreach (var cmd in commands)
            {
                var names = new List<string> { cmd.Name };
                names.AddRange(cmd.Aliases);
                var nameStr = string.Join(", ", names);
                Log.Print($"  {nameStr} - {cmd.Description}");
            }
        }
    }
}
