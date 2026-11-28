using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 工位配置数据
    /// </summary>
    internal sealed class CockpitProvider
    {
        private readonly ProviderContext context;

        public CockpitProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetCockpitResponsePacket BuildCockpit()
        {
            return new GetCockpitResponsePacket
            {
                Assignments = context.Save.Cockpit ?? Array.Empty<CockpitAssignment>()
            };
        }

        public SetCockpitResponsePacket SetCockpit(SetCockpitRequestPacket request)
        {
            context.Save.Cockpit = request.Assignments ?? Array.Empty<CockpitAssignment>();
            context.SaveGame();
            return new SetCockpitResponsePacket();
        }
    }
}

