using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetLimitActivityTimesResponsePacket : Packet
    {
        [Key(0)]
        public LimitActivityTimeSummary[] Times { get; set; } = System.Array.Empty<LimitActivityTimeSummary>();
    }
}
