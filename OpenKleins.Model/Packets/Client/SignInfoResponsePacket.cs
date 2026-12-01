using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class SignInfoResponsePacket : Packet
    {
        [Key(0)]
        public uint TodaySigned { get; set; }

        [Key(1)]
        public uint Month { get; set; }

        [Key(2)]
        public uint Times { get; set; }

        [Key(3)]
        public SignDaySummary[] Days { get; set; } = System.Array.Empty<SignDaySummary>();
    }
}
