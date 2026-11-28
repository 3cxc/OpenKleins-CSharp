using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理抽卡请求
    /// </summary>
    internal sealed class HeroBuyRequestPacketProcessor : PacketProcessor<HeroBuyRequestPacket>
    {
        private readonly PacketDataProvider data;

        public HeroBuyRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(HeroBuyRequestPacket packet, int peerId)
        {
            Send(peerId, data.DrawRecruit(packet.PoolId, packet.Times));
        }
    }
}

