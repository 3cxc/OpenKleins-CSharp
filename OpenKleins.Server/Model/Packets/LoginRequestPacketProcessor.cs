using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理登录请求
    /// </summary>
    internal sealed class LoginRequestPacketProcessor : PacketProcessor<LoginRequestPacket>
    {
        private readonly PacketDataProvider data;

        public LoginRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(LoginRequestPacket packet, int peerId)
        {
            data.EnsurePlayer();
            Send(peerId, new LoginResponsePacket
            {
                Player = data.BuildPlayer(),
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                FirstLogin = false
            });
        }
    }
}

