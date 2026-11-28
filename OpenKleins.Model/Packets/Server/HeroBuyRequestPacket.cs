using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class HeroBuyRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "hero_buy_request";

        [Key(2)]
        public uint Times { get; set; }

        [Key(3)]
        public uint PoolId { get; set; }
    }
}

