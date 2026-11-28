using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理商店购买请求
    /// </summary>
    internal sealed class ShopBuyRequestPacketProcessor : PacketProcessor<ShopBuyRequestPacket>
    {
        public ShopBuyRequestPacketProcessor(LiteNetLibServerService network)
            : base(network)
        {
        }

        protected override void Handle(ShopBuyRequestPacket packet, int peerId)
        {
            Send(peerId, new ShopBuyResponsePacket { Success = false });
        }
    }
}

