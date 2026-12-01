using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class AskRoomRequestPacket : Packet
    {
        [Key(0)]
        public int FloorIndex { get; set; }

        [Key(1)]
        public int RoomIndex { get; set; }
    }
}
