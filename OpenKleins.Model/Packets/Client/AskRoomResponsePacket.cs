using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class AskRoomResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "ask_room_response";

        [Key(2)]
        public uint HostRoleId { get; set; }

        [Key(3)]
        public uint MoveInTime { get; set; }
    }
}

