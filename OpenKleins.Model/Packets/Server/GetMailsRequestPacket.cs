using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetMailsRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_mails_request";

        [Key(2)]
        public uint Page { get; set; }

        [Key(3)]
        public uint MaxCount { get; set; }
    }
}

