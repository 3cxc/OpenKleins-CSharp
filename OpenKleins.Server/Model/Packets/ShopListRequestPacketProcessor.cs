using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理商店分类请求
    /// </summary>
    internal sealed class ShopListRequestPacketProcessor : PacketProcessor<ShopListRequestPacket>
    {
        public ShopListRequestPacketProcessor(LiteNetLibServerService network)
            : base(network)
        {
        }

        protected override void Handle(ShopListRequestPacket packet, int peerId)
        {
            Send(peerId, new ShopListResponsePacket());
        }
    }
}

