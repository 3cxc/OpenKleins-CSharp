using OpenKleins.Model;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Client.Packets.Abstract
{
    /// <summary>
    /// 处理器共享的服务端请求会话
    /// </summary>
    internal sealed class ClientPacketSession
    {
        private readonly NetworkClient link;
        private readonly SemaphoreSlim helloGate = new SemaphoreSlim(1, 1);
        private volatile bool helloDone;
        private HelloResponsePacket? hello;

        internal ClientPacketSession(NetworkClient link)
        {
            this.link = link;
        }

        internal HelloResponsePacket? Hello
        {
            get { return hello; }
        }

        /// <summary>
        /// 确保握手完成, 返回缓存的握手结果
        /// </summary>
        internal async Task<HelloResponsePacket> EnsureHelloAsync(CancellationToken token)
        {
            if (helloDone)
            {
                return hello!;
            }

            await helloGate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (!helloDone)
                {
                    var version = typeof(NetworkClient).Assembly.GetName().Version
                        ?? throw new InvalidOperationException("Assembly version is not defined.");

                    var request = new HelloRequestPacket
                    {
                        ClientVersion = version.ToString(),
                        Channel = "steam",
                        ProtocolVersion = ProtocolInfo.ProtocolVersion,
                        GameBuild = link.GameBuild
                    };

                    hello = await link.RequestAsync<HelloResponsePacket>(request, TimeSpan.FromSeconds(10), token).ConfigureAwait(false);
                    helloDone = true;
                }
            }
            finally
            {
                helloGate.Release();
            }

            return hello!;
        }

        internal async Task<T> RequestAsync<T>(Packet request, CancellationToken token) where T : Packet
        {
            await EnsureHelloAsync(token).ConfigureAwait(false);
            return await link.RequestAsync<T>(request, TimeSpan.FromSeconds(10), token).ConfigureAwait(false);
        }
    }
}
