using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 购买结果和背包变化
    /// </summary>
    [MessagePackObject]
    public sealed class ShopBuyResponsePacket : Packet
    {
        [Key(0)]
        public ItemStack[] Items { get; set; } = System.Array.Empty<ItemStack>();

        [Key(1)]
        public bool Success { get; set; }
    }
}
