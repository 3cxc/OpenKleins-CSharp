using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class AskRoomRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "ask_room_request";

        [Key(2)]
        public int FloorIndex { get; set; }

        [Key(3)]
        public int RoomIndex { get; set; }
    }
}

