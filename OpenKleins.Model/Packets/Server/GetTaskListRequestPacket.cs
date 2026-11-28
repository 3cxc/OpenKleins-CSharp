using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetTaskListRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_task_list_request";

        [Key(2)]
        public uint TaskType { get; set; }

        [Key(3)]
        public uint Param { get; set; }
    }
}

