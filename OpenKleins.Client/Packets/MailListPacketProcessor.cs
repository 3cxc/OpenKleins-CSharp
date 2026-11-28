using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理历史邮件列表请求
    /// </summary>
    [GameCommand(1080)]
    internal sealed class MailListPacketProcessor : ClientPacketProcessor
    {
        internal MailListPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var result = await Session.RequestAsync<GetMailsResponsePacket>(
                new GetMailsRequestPacket
                {
                    Page = (uint)ProtoReader.GetVarint(fields, 1, 1),
                    MaxCount = (uint)ProtoReader.GetVarint(fields, 2, 200)
                },
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            body.WriteVarint(1, 0);
            if (result.Mails != null)
            {
                for (var i = 0; i < result.Mails.Length; i++)
                {
                    var mail = result.Mails[i];
                    var data = new ProtoWriter();
                    data.WriteVarint(1, mail.MailId);
                    data.WriteVarint(2, mail.MailType);
                    data.WriteVarint(3, (ulong)mail.ReceiveTime);
                    data.WriteVarint(4, (ulong)mail.ExpireTime);
                    data.WriteVarint(5, mail.State);
                    data.WriteString(6, mail.Title ?? string.Empty);
                    data.WriteString(7, mail.Content ?? string.Empty);

                    // 无附件邮件也写入一个数量为 0 的占位道具
                    var item = new ProtoWriter();
                    item.WriteVarint(1, mail.ItemId != 0 ? mail.ItemId : 1);
                    item.WriteVarint(2, mail.ItemCount);
                    data.WriteMessage(8, item);

                    data.WriteString(10, mail.Sender ?? string.Empty);
                    data.WriteVarint(11, 0);
                    body.WriteMessage(2, data);
                }
            }

            return body.ToArray();
        }
    }
}
