using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class SignResponsePacket : Packet
    {
        [Key(0)]
        public uint ItemId { get; set; }

        [Key(1)]
        public uint ItemCount { get; set; }

        [Key(2)]
        public SignInfoResponsePacket Info { get; set; } = new SignInfoResponsePacket();
    }
}
