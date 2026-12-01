using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class AskRoomResponsePacket : Packet
    {
        [Key(0)]
        public uint HostRoleId { get; set; }

        [Key(1)]
        public uint MoveInTime { get; set; }
    }
}
