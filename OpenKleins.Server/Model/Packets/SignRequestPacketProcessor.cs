using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class SignRequestPacketProcessor : PacketProcessor<SignRequestPacket>
    {
        private readonly PacketDataProvider data;

        public SignRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(SignRequestPacket packet, int peerId)
        {
            Send(peerId, data.SignToday());
        }
    }
}

