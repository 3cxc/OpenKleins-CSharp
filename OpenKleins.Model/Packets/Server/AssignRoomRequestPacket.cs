using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class AssignRoomRequestPacket : Packet
    {
        [Key(0)]
        public uint RoleId { get; set; }

        [Key(1)]
        public int FloorIndex { get; set; }

        [Key(2)]
        public int RoomIndex { get; set; }
    }
}
