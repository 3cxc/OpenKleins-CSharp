namespace OpenKleins.Server.Model.DataStructures.Inventory
{
    /// <summary>
    /// 背包物品
    /// </summary>
    public sealed class InventoryItem
    {
        public uint Id { get; set; }
        public long Count { get; set; }
    }
}
