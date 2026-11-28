using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 商店分类
    /// </summary>
    [MessagePackObject]
    public sealed class ShopCategorySummary
    {
        [Key(0)]
        public int Type { get; set; }

        [Key(1)]
        public ShopLabelSummary[] Labels { get; set; } = System.Array.Empty<ShopLabelSummary>();
    }
}







