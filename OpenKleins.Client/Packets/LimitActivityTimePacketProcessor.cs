using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理限时活动查询，返回服务端配置的全部限时活动
    /// </summary>
    [GameCommand(1401)]
    internal sealed class LimitActivityTimePacketProcessor : ClientPacketProcessor
    {
        internal LimitActivityTimePacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetLimitActivityTimesResponsePacket>(
                new GetLimitActivityTimesRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            if (result.Times != null)
            {
                for (var i = 0; i < result.Times.Length; i++)
                {
                    var time = result.Times[i];
                    var item = new ProtoWriter();
                    item.WriteVarint(1, time.TimeId);
                    item.WriteVarint(2, time.State);
                    item.WriteVarint(3, (ulong)Math.Max(0, time.PartAStartTime));
                    item.WriteVarint(4, (ulong)Math.Max(0, time.PartAEndTime));
                    item.WriteVarint(5, (ulong)Math.Max(0, time.PartBStartTime));
                    item.WriteVarint(6, (ulong)Math.Max(0, time.PartBEndTime));
                    item.WriteVarint(7, time.ActivityType);
                    body.WriteMessage(1, item);
                }
            }

            return body.ToArray();
        }
    }
}
