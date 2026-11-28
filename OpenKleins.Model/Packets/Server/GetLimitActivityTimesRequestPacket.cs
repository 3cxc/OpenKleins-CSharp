using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetLimitActivityTimesRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_limit_activity_times_request";
    }
}

