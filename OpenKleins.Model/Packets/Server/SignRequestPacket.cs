using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class SignRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "sign_request";
    }
}

