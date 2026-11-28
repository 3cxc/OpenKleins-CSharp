using OpenKleins.Server.Model.Commands.Abstract;
using OpenKleins.Server.Model.Logging;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Commands
{
    /// <summary>
    /// 查看服务器状态
    /// </summary>
    internal sealed class StatusCommand : Command
    {
        private readonly StatusService status;

        public StatusCommand(StatusService status)
        {
            this.status = status;
        }

        public override string Name => "status";

        public override string Description => "View the server status.";

        public override void Execute(string[] args)
        {
            Log.Print(status.GetSummary() + ", state " + status.State);
        }
    }
}
