using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetTaskListResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_task_list_response";

        [Key(2)]
        public TaskTypeSummary Type { get; set; } = new TaskTypeSummary();
    }
}

