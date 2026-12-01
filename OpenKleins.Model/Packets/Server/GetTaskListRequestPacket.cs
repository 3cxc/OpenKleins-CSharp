using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetTaskListRequestPacket : Packet
    {
        [Key(0)]
        public uint TaskType { get; set; }

        [Key(1)]
        public uint Param { get; set; }
    }
}
