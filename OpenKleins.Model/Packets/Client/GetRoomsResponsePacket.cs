using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetRoomsResponsePacket : Packet
    {
        [Key(0)]
        public RoomAssignment[] Rooms { get; set; } = System.Array.Empty<RoomAssignment>();

        [Key(1)]
        public int[] UnlockedFloors { get; set; } = System.Array.Empty<int>();
    }
}
