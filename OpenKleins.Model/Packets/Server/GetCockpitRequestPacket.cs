using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetCockpitRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_cockpit_request";
    }
}

