using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理服务器设置查询
    /// </summary>
    [GameCommand(1235)]
    internal sealed class GetSettingsPacketProcessor : ClientPacketProcessor
    {
        internal GetSettingsPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetSettingsResponsePacket>(
                new GetSettingsRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            if (result.Settings != null)
            {
                for (var i = 0; i < result.Settings.Length; i++)
                {
                    var item = new ProtoWriter();
                    item.WriteVarint(1, result.Settings[i].Key);
                    item.WriteVarint(2, result.Settings[i].IntValue);
                    if (!string.IsNullOrEmpty(result.Settings[i].StrValue))
                    {
                        item.WriteString(3, result.Settings[i].StrValue);
                    }

                    body.WriteMessage(1, item);
                }
            }

            return body.ToArray();
        }
    }
}
