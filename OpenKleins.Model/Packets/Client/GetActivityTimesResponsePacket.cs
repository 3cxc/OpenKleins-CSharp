using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetActivityTimesResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_activity_times_response";

        [Key(2)]
        public ActivityTimeSummary[] Times { get; set; } = System.Array.Empty<ActivityTimeSummary>();
    }
}

