using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理心跳请求，直接返回空响应，保持业务连接存活
    /// </summary>
    [GameCommand(1005)]
    internal sealed class HeartPacketProcessor : ClientPacketProcessor
    {
        internal HeartPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            return Task.FromResult(Array.Empty<byte>());
        }
    }
}
