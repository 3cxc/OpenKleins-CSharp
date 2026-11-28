using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理卡池信息请求
    /// </summary>
    internal sealed class RecruitInfoRequestPacketProcessor : PacketProcessor<RecruitInfoRequestPacket>
    {
        private readonly PacketDataProvider data;

        public RecruitInfoRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(RecruitInfoRequestPacket packet, int peerId)
        {
            Send(peerId, new RecruitInfoResponsePacket { Pools = data.BuildRecruitPools() });
        }
    }
}

