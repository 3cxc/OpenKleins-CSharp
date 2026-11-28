namespace OpenKleins.Server.Model.DataStructures.Mail
{
    /// <summary>
    /// 邮件信息
    /// </summary>
    public sealed class MailboxMail
    {
        public ulong MailId { get; set; }

        public int TemplateId { get; set; }

        public uint MailType { get; set; }

        public long ReceiveTime { get; set; }

        public long ExpireTime { get; set; }

        public uint State { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Sender { get; set; } = string.Empty;

        public uint ItemId { get; set; }

        public uint ItemCount { get; set; }
    }
}
