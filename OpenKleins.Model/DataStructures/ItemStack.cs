using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 背包物品
    /// </summary>
    [MessagePackObject]
    public sealed class ItemStack
    {
        [Key(0)]
        public uint Id { get; set; }

        [Key(1)]
        public long Count { get; set; }
    }
}







