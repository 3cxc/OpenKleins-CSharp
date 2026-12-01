using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetTaskTypesResponsePacket : Packet
    {
        [Key(0)]
        public TaskTypeSummary[] Types { get; set; } = System.Array.Empty<TaskTypeSummary>();
    }
}
