using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class SignResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "sign_response";

        [Key(2)]
        public uint ItemId { get; set; }

        [Key(3)]
        public uint ItemCount { get; set; }

        [Key(4)]
        public SignInfoResponsePacket Info { get; set; } = new SignInfoResponsePacket();
    }
}

