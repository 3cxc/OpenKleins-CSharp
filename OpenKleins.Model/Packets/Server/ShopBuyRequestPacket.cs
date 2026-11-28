using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 商店购买请求, 带分类, 标签, 商品和数量
    /// </summary>
    [MessagePackObject]
    public sealed class ShopBuyRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "shop_buy_request";

        [Key(2)]
        public int Type { get; set; }

        [Key(3)]
        public int LabelId { get; set; }

        [Key(4)]
        public int ItemId { get; set; }

        [Key(5)]
        public int Count { get; set; }
    }
}








