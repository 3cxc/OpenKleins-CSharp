using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class SetCockpitRequestPacket : Packet
    {
        [Key(0)]
        public CockpitAssignment[] Assignments { get; set; } = System.Array.Empty<CockpitAssignment>();
    }
}
