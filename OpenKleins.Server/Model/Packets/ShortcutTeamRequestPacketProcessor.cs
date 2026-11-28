using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class ShortcutTeamRequestPacketProcessor : PacketProcessor<ShortcutTeamRequestPacket>
    {
        private readonly PacketDataProvider data;

        public ShortcutTeamRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(ShortcutTeamRequestPacket packet, int peerId)
        {
            Send(peerId, data.ShortcutTeam(packet));
        }
    }
}

