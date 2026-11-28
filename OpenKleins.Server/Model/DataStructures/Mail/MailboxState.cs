namespace OpenKleins.Server.Model.DataStructures.Mail
{
    /// <summary>
    /// 邮箱状态
    /// </summary>
    public sealed class MailboxState
    {
        public MailboxMail[] Mails { get; set; } = Array.Empty<MailboxMail>();
    }
}
