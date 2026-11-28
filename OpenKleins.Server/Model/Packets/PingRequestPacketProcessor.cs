using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理心跳请求
    /// </summary>
    internal sealed class PingRequestPacketProcessor : PacketProcessor<PingRequestPacket>
    {
        public PingRequestPacketProcessor(LiteNetLibServerService network)
            : base(network)
        {
        }

        protected override void Handle(PingRequestPacket packet, int peerId)
        {
            Send(peerId, new PongResponsePacket
            {
                ClientTime = packet.ClientTime,
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            });
        }
    }
}

