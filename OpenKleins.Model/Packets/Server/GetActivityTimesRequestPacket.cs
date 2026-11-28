using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetActivityTimesRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_activity_times_request";
    }
}

