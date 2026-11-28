using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 商店标签
    /// </summary>
    [MessagePackObject]
    public sealed class ShopLabelSummary
    {
        [Key(0)]
        public int LabelId { get; set; }

        [Key(1)]
        public ShopItemSummary[] Items { get; set; } = System.Array.Empty<ShopItemSummary>();
    }
}







