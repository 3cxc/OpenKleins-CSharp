using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理引导完成查询，让客户端跳过引导
    /// </summary>
    [GameCommand(1198)]
    internal sealed class CompleteGuidePacketProcessor : ClientPacketProcessor
    {
        internal CompleteGuidePacketProcessor(ClientPacketSession session) : base(session) { }

        internal override Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            // CSGetAllCompletedGuideRes.GmFinishGuide (field 3, bool) = true
            return Task.FromResult(new byte[] { 0x18, 0x01 });
        }
    }
}
