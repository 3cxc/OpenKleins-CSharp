using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理开始关卡请求
    /// </summary>
    internal sealed class StageStartRequestPacketProcessor : PacketProcessor<StageStartRequestPacket>
    {
        private readonly PacketDataProvider data;

        public StageStartRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(StageStartRequestPacket packet, int peerId)
        {
            Send(peerId, new StageStartResponsePacket
            {
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Roles = data.BuildTeamRoles(packet.GroupIndex),
                BattleId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });
        }
    }
}

