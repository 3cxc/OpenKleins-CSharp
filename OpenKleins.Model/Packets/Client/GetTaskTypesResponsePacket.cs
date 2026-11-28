using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetTaskTypesResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_task_types_response";

        [Key(2)]
        public TaskTypeSummary[] Types { get; set; } = System.Array.Empty<TaskTypeSummary>();
    }
}

