using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetMailsResponsePacket : Packet
    {
        [Key(0)]
        public MailSummary[] Mails { get; set; } = System.Array.Empty<MailSummary>();
    }
}
