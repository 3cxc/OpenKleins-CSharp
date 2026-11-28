using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetRoomsRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_rooms_request";
    }
}

