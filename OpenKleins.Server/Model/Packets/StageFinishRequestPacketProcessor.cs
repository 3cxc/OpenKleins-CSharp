using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理关卡结算请求
    /// </summary>
    internal sealed class StageFinishRequestPacketProcessor : PacketProcessor<StageFinishRequestPacket>
    {
        private readonly PacketDataProvider data;

        public StageFinishRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(StageFinishRequestPacket packet)
        {
            var win = packet.Result == 1;
            if (win)
            {
                data.FinishStage(packet.Type, packet.Chapter, packet.Main, packet.Minor, 1);
            }

            Send(new StageFinishResponsePacket
            {
                Score = win ? 1 : 0,
                Roles = data.BuildRoles()
            });
        }
    }
}

