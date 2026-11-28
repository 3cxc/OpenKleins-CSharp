using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class SetCockpitRequestPacketProcessor : PacketProcessor<SetCockpitRequestPacket>
    {
        private readonly PacketDataProvider data;

        public SetCockpitRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(SetCockpitRequestPacket packet, int peerId)
        {
            Send(peerId, data.SetCockpit(packet));
        }
    }
}

