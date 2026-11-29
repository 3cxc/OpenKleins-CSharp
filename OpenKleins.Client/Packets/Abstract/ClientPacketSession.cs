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

        internal ClientPacketSession(NetworkClient link)
        {
            this.link = link;
        }

        internal async Task<T> RequestAsync<T>(Packet request, CancellationToken token) where T : Packet
        {
            if (!helloDone)
            {
                await helloGate.WaitAsync(token).ConfigureAwait(false);
                try
                {
                    if (!helloDone)
                    {
                        var version = typeof(NetworkClient).Assembly.GetName().Version
                            ?? throw new InvalidOperationException("Assembly version is not defined.");

                        var hello = new HelloRequestPacket
                        {
                            ClientVersion = version.ToString(),
                            Channel = "steam",
                            ProtocolVersion = ProtocolInfo.ProtocolVersion
                        };
                        await link.RequestAsync<HelloResponsePacket>(hello, TimeSpan.FromSeconds(10), token).ConfigureAwait(false);
                        helloDone = true;
                    }
                }
                finally
                {
                    helloGate.Release();
                }
            }

            return await link.RequestAsync<T>(request, TimeSpan.FromSeconds(10), token).ConfigureAwait(false);
        }
    }
}
