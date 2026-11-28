using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetCockpitResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_cockpit_response";

        [Key(2)]
        public CockpitAssignment[] Assignments { get; set; } = System.Array.Empty<CockpitAssignment>();
    }
}

