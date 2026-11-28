using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 商店商品
    /// </summary>
    [MessagePackObject]
    public sealed class ShopItemSummary
    {
        [Key(0)]
        public int Id { get; set; }

        [Key(1)]
        public int Count { get; set; }

        [Key(2)]
        public int MaxCount { get; set; }

        [Key(3)]
        public int RechargePointId { get; set; }

        [Key(4)]
        public int[] CostItemIds { get; set; } = System.Array.Empty<int>();

        [Key(5)]
        public int[] CostCounts { get; set; } = System.Array.Empty<int>();
    }
}







