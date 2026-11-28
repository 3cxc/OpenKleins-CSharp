using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetSettingsRequestPacketProcessor : PacketProcessor<GetSettingsRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetSettingsRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetSettingsRequestPacket packet, int peerId)
        {
            Send(peerId, data.GetSettings());
        }
    }
}

