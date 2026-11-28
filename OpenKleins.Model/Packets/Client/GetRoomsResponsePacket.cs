using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetRoomsResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_rooms_response";

        [Key(2)]
        public RoomAssignment[] Rooms { get; set; } = System.Array.Empty<RoomAssignment>();

        [Key(3)]
        public int[] UnlockedFloors { get; set; } = System.Array.Empty<int>();
    }
}

