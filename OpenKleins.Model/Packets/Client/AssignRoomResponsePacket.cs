using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class AssignRoomResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "assign_room_response";
    }
}

