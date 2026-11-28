using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理活动时间查询，返回服务端配置的全部活动
    /// </summary>
    [GameCommand(1347)]
    internal sealed class ActivityTimePacketProcessor : ClientPacketProcessor
    {
        internal ActivityTimePacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetActivityTimesResponsePacket>(
                new GetActivityTimesRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            if (result.Times != null)
            {
                for (var i = 0; i < result.Times.Length; i++)
                {
                    var item = new ProtoWriter();
                    item.WriteVarint(1, result.Times[i].TimeId);
                    item.WriteVarint(2, result.Times[i].ActivityType);
                    item.WriteVarint(3, result.Times[i].State);
                    item.WriteVarint(4, 0);
                    item.WriteVarint(5, 0);
                    body.WriteMessage(1, item);
                }
            }

            return body.ToArray();
        }
    }
}
