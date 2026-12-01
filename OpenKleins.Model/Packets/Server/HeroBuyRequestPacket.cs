using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class HeroBuyRequestPacket : Packet
    {
        [Key(0)]
        public uint Times { get; set; }

        [Key(1)]
        public uint PoolId { get; set; }
    }
}
