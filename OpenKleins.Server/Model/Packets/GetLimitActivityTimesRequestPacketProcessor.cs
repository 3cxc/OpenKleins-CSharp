using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理限时活动时间查询
    /// </summary>
    internal sealed class GetLimitActivityTimesRequestPacketProcessor : PacketProcessor<GetLimitActivityTimesRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetLimitActivityTimesRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetLimitActivityTimesRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildLimitActivityTimes());
        }
    }
}
