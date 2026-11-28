using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理累计充值信息查询，返回空响应
    /// </summary>
    [GameCommand(1422)]
    internal sealed class AccumulateRechargePacketProcessor : ClientPacketProcessor
    {
        internal AccumulateRechargePacketProcessor(ClientPacketSession session) : base(session) { }

        internal override Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var body = new ProtoWriter();
            body.WriteInt32(1, 0);
            return Task.FromResult(body.ToArray());
        }
    }
}
