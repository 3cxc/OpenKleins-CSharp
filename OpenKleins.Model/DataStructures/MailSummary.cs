using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    [MessagePackObject]
    public sealed class MailSummary
    {
        [Key(0)]
        public ulong MailId { get; set; }

        [Key(1)]
        public uint MailType { get; set; }

        [Key(2)]
        public long ReceiveTime { get; set; }

        [Key(3)]
        public long ExpireTime { get; set; }

        [Key(4)]
        public uint State { get; set; }

        [Key(5)]
        public string Title { get; set; } = string.Empty;

        [Key(6)]
        public string Content { get; set; } = string.Empty;

        [Key(7)]
        public string Sender { get; set; } = string.Empty;

        [Key(8)]
        public uint ItemId { get; set; }

        [Key(9)]
        public uint ItemCount { get; set; }
    }
}
