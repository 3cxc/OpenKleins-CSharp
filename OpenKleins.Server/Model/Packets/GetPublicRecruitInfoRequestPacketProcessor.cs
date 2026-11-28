using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理舍友访募信息查询
    /// </summary>
    internal sealed class GetPublicRecruitInfoRequestPacketProcessor : PacketProcessor<GetPublicRecruitInfoRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetPublicRecruitInfoRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetPublicRecruitInfoRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildPublicRecruitInfo());
        }
    }
}
