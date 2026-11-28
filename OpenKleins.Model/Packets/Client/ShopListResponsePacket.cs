using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 商店分类和标签
    /// </summary>
    [MessagePackObject]
    public sealed class ShopListResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "shop_list_response";

        [Key(2)]
        public ShopCategorySummary[] Categories { get; set; } = System.Array.Empty<ShopCategorySummary>();
    }
}








