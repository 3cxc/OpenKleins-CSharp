using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetCockpitResponsePacket : Packet
    {
        [Key(0)]
        public CockpitAssignment[] Assignments { get; set; } = System.Array.Empty<CockpitAssignment>();
    }
}
