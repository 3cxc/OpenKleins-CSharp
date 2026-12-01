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
        [Key(0)]
        public ShopCategorySummary[] Categories { get; set; } = System.Array.Empty<ShopCategorySummary>();
    }
}
