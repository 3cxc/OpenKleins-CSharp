using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class SignInfoRequestPacketProcessor : PacketProcessor<SignInfoRequestPacket>
    {
        private readonly PacketDataProvider data;

        public SignInfoRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(SignInfoRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildSignInfo());
        }
    }
}

