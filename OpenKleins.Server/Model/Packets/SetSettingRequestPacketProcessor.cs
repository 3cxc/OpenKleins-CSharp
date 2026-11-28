using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class SetSettingRequestPacketProcessor : PacketProcessor<SetSettingRequestPacket>
    {
        private readonly PacketDataProvider data;

        public SetSettingRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(SetSettingRequestPacket packet, int peerId)
        {
            Send(peerId, data.SetSetting(packet));
        }
    }
}

