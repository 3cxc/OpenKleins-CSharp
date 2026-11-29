using OpenKleins.Server.Model.Commands.Abstract;
using OpenKleins.Server.Model.Logging;
using System.Collections.Concurrent;

namespace OpenKleins.Server.Model.Commands.Processor
{
    public partial class CommandHandler
    {
        private readonly Dictionary<string, Command> _commands = new Dictionary<string, Command>();

        private readonly ConcurrentQueue<string> _commandQueue = new();

        public void Enqueue(string line) => _commandQueue.Enqueue(line);

        /// <summary>
        /// 处理所有排队的命令
        /// </summary>
        public void ProcessQueue()
        {
            while (_commandQueue.TryDequeue(out string? line))
            {
                ParseAndEmit(line);
            }
        }

        private void ParseAndEmit(string line)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return;
            string cmd = parts[0].ToLower();
            string[] args = parts[1..];  // 使用范围切片
            ExecuteCommand(cmd, args);
        }

        public void ExecuteCommand(string cmd, string[] args)
        {
            if (_commands.TryGetValue(cmd, out var command))
            {
                try
                {
                    command.Execute(args);
                }
                catch (Exception ex)
                {
                    Log.PrintErr($"[CommandHandler] Error occurred while executing command {cmd}:", ex);
                }
            }
            else
            {
                Log.PrintErr($"[CommandHandler] unknown command: {cmd}");
            }
        }

        public void Register(Command command)
        {
            string name = command.Name.ToLower();
            if (_commands.ContainsKey(name))
            {
                Log.PrintWarning($"[CommandHandler] Command {name} already exists!");
                return;
            }
            _commands[name] = command;

            foreach (string alias in command.Aliases)
            {
                string aliasLower = alias.ToLower();
                if (_commands.ContainsKey(aliasLower))
                {
                    Log.PrintWarning($"[CommandHandler] Alias {aliasLower} is already in use!");
                    continue;
                }
                _commands[aliasLower] = command;
            }

#if DEBUG
            Log.Debug($"[CommandHandler] Command {name} registered successfully.");
#endif
        }

        public IEnumerable<Command> GetAllCommands() => _commands.Values.Distinct();
    }
}



