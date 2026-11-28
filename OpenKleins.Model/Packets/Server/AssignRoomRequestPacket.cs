using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class AssignRoomRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "assign_room_request";

        [Key(2)]
        public uint RoleId { get; set; }

        [Key(3)]
        public int FloorIndex { get; set; }

        [Key(4)]
        public int RoomIndex { get; set; }
    }
}

