using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.DataStructures.Mail;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 邮箱邮件和邮箱数据
    /// </summary>
    internal sealed class MailProvider
    {
        private readonly ProviderContext context;

        public MailProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetMailsResponsePacket BuildMails()
        {
            var save = context.Save;
            if (save.Mailbox == null)
            {
                save.Mailbox = new MailboxState();
            }

            if (save.Mailbox.Mails == null)
            {
                save.Mailbox.Mails = Array.Empty<MailboxMail>();
            }

            if (save.Mailbox.Mails.Length == 0)
            {
                var rows = context.Resources.GetRows("dataconfig_system_mail");
                var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var seeded = new List<MailboxMail>(rows.Length);

                for (var i = 0; i < rows.Length; i++)
                {
                    var row = rows[i];
                    var id = row.GetInt("id", 0);
                    if (id <= 0)
                    {
                        continue;
                    }

                    var itemId = 0L;
                    var itemCount = 0L;
                    var awards = ConfigReader.GetFieldValue(row, "award_item_list");
                    if (awards != null && awards.Kind == (int)ConfigValueKind.Array && awards.Items.Length > 0)
                    {
                        itemId = ConfigReader.GetNestedLong(awards.Items[0], "item_id", 0);
                        itemCount = ConfigReader.GetNestedLong(awards.Items[0], "item_count", 0);
                    }

                    var expire = Math.Max(30L * 24 * 3600, row.GetInt("expire", 0));
                    seeded.Add(new MailboxMail
                    {
                        MailId = (ulong)id,
                        TemplateId = id,
                        MailType = (uint)Math.Max(0, row.GetInt("mail_type", 0)),
                        ReceiveTime = now,
                        ExpireTime = now + expire,
                        // 所有邮件一律标记为已领取
                        State = 2,
                        Title = row.GetString("title", string.Empty),
                        Content = row.GetString("content", string.Empty),
                        Sender = row.GetString("sender", string.Empty),
                        ItemId = itemId > 0 ? (uint)itemId : 0,
                        ItemCount = itemCount > 0 ? (uint)itemCount : 0
                    });
                }

                save.Mailbox.Mails = seeded.ToArray();
                context.SaveGame();
            }

            var mails = new List<MailSummary>(save.Mailbox.Mails.Length);
            for (var i = 0; i < save.Mailbox.Mails.Length; i++)
            {
                var mail = save.Mailbox.Mails[i];
                mails.Add(new MailSummary
                {
                    MailId = mail.MailId,
                    MailType = mail.MailType,
                    ReceiveTime = mail.ReceiveTime,
                    ExpireTime = mail.ExpireTime,
                    State = mail.State,
                    Title = mail.Title,
                    Content = mail.Content,
                    Sender = mail.Sender,
                    ItemId = mail.ItemId,
                    ItemCount = mail.ItemCount
                });
            }

            return new GetMailsResponsePacket { Mails = mails.ToArray() };
        }
    }
}

