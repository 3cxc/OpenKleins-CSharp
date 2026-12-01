using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetActivityTimesResponsePacket : Packet
    {
        [Key(0)]
        public ActivityTimeSummary[] Times { get; set; } = System.Array.Empty<ActivityTimeSummary>();
    }
}
