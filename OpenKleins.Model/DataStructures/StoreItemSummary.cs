using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 玩家背包中的道具
    /// </summary>
    [MessagePackObject]
    public sealed class StoreItemSummary
    {
        [Key(0)]
        public uint Id { get; set; }

        [Key(1)]
        public uint Count { get; set; }
    }
}
