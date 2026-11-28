using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetCockpitRequestPacketProcessor : PacketProcessor<GetCockpitRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetCockpitRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetCockpitRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildCockpit());
        }
    }
}

