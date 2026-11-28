using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class SetCockpitResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "set_cockpit_response";
    }
}

