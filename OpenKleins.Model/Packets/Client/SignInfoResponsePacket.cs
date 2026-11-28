using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class SignInfoResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "sign_info_response";

        [Key(2)]
        public uint TodaySigned { get; set; }

        [Key(3)]
        public uint Month { get; set; }

        [Key(4)]
        public uint Times { get; set; }

        [Key(5)]
        public SignDaySummary[] Days { get; set; } = System.Array.Empty<SignDaySummary>();
    }
}

