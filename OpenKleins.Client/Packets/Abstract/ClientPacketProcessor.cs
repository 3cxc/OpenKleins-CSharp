namespace OpenKleins.Client.Packets.Abstract
{
    /// <summary>
    /// 客户端游戏命令处理器基类
    /// </summary>
    internal abstract class ClientPacketProcessor
    {
        protected readonly ClientPacketSession Session;

        protected ClientPacketProcessor(ClientPacketSession session)
        {
            Session = session;
        }

        internal abstract Task<byte[]> HandleAsync(
            GameCommandPacket packet,
            CancellationToken token);
    }
}
