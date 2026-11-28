using OpenKleins.Model;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理握手请求
    /// </summary>
    internal sealed class HelloRequestPacketProcessor : PacketProcessor<HelloRequestPacket>
    {
        private readonly GameResourceLoaderService resources;

        public HelloRequestPacketProcessor(LiteNetLibServerService network, GameResourceLoaderService resources)
            : base(network)
        {
            this.resources = resources;
        }

        protected override void Handle(HelloRequestPacket packet, int peerId)
        {
            if (packet.ProtocolVersion != ProtocolInfo.ProtocolVersion)
            {
                Send(peerId, new ErrorPacket { Code = 409, Message = "protocol version mismatch" });
                return;
            }

            Send(peerId, new HelloResponsePacket
            {
                ServerVersion = ProtocolInfo.ServerVersion,
                ProtocolVersion = ProtocolInfo.ProtocolVersion,
                Channel = resources.Channel
            });
        }
    }
}

