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
        public override string TypeId { get; set; } = "shop_buy_response";

        [Key(2)]
        public ItemStack[] Items { get; set; } = System.Array.Empty<ItemStack>();

        [Key(3)]
        public bool Success { get; set; }
    }
}








