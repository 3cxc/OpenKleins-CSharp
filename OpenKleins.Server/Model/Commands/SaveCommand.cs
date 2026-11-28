using OpenKleins.Server.Model.Commands.Abstract;
using OpenKleins.Server.Model.Logging;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Commands
{
    /// <summary>
    /// 保存当前存档
    /// </summary>
    internal sealed class SaveCommand : Command
    {
        private readonly SaveService saves;
        private readonly StatusService status;

        public SaveCommand(SaveService saves, StatusService status)
        {
            this.saves = saves;
            this.status = status;
        }

        public override string Name => "save";

        public override string Description => "Save the game immediately.";

        public override void Execute(string[] args)
        {
            saves.QueueSave();
            status.MarkSaved();
            Log.Print("Game saved.");
        }
    }
}
