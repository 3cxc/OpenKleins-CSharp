using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取商店分类的请求
    /// </summary>
    [MessagePackObject]
    public sealed class ShopListRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "shop_list_request";

    }
}








