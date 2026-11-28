using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetMailsResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_mails_response";

        [Key(2)]
        public MailSummary[] Mails { get; set; } = System.Array.Empty<MailSummary>();
    }
}

