using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class SetCockpitRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "set_cockpit_request";

        [Key(2)]
        public CockpitAssignment[] Assignments { get; set; } = System.Array.Empty<CockpitAssignment>();
    }
}

