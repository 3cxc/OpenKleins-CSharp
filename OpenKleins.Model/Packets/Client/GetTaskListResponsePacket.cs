using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetTaskListResponsePacket : Packet
    {
        [Key(0)]
        public TaskTypeSummary Type { get; set; } = new TaskTypeSummary();
    }
}
