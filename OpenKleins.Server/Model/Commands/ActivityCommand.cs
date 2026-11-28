using OpenKleins.Server.Model.Commands.Abstract;
using OpenKleins.Server.Model.Logging;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Commands
{
    /// <summary>
    /// 切换当前活动时间
    /// </summary>
    internal sealed class ActivityCommand : Command
    {
        private readonly SaveService saves;

        public ActivityCommand(SaveService saves)
        {
            this.saves = saves;
        }

        public override string Name => "activity";

        public override string? Description => "switch activity time.";

        public override void Execute(string[] args)
        {
            if (args.Length == 0 || !int.TryParse(args[0], out var timeId))
            {
                Log.Print("usage: activity <time_id|0>, 0 means all activities open.");
                return;
            }

            saves.Current.ActiveActivityTimeId = Math.Max(0, timeId);
            Log.Print(timeId == 0 ? "已恢复全部活动" : "当前活动已切换为 " + timeId);
        }
    }
}
