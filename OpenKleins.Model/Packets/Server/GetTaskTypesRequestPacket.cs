using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetTaskTypesRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_task_types_request";
    }
}

