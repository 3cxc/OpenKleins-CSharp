using OpenKleins.Model;
using OpenKleins.Server.Model.Logging;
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

        protected override void Handle(HelloRequestPacket packet)
        {
            var version = typeof(Program).Assembly.GetName().Version
                ?? throw new InvalidOperationException("Assembly version is not defined.");

            if (packet.ProtocolVersion != ProtocolInfo.ProtocolVersion || packet.ClientVersion != version.ToString())
            {
                Send(new ErrorPacket { Code = 409, Message = "protocol version mismatch" });
                return;
            }

            var configReady = !resources.IsEmpty
                && !resources.ForceConfig
                && !string.IsNullOrEmpty(resources.GameBuild)
                && resources.GameBuild == packet.GameBuild;

            Log.Print("hello config-ready=" + configReady.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + " server-build=" + (string.IsNullOrEmpty(resources.GameBuild) ? "<none>" : resources.GameBuild)
                + " client-build=" + (string.IsNullOrEmpty(packet.GameBuild) ? "<none>" : packet.GameBuild));

            Send(new HelloResponsePacket
            {
                ServerVersion = version.ToString(),
                ProtocolVersion = ProtocolInfo.ProtocolVersion,
                Channel = resources.Channel,
                ConfigReady = configReady,
                ConfigBuild = resources.GameBuild
            });
        }
    }
}

