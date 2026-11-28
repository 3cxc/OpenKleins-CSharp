using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetLimitActivityTimesResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_limit_activity_times_response";

        [Key(2)]
        public LimitActivityTimeSummary[] Times { get; set; } = System.Array.Empty<LimitActivityTimeSummary>();
    }
}

