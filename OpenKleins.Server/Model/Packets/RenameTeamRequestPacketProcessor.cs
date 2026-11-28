using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class RenameTeamRequestPacketProcessor : PacketProcessor<RenameTeamRequestPacket>
    {
        private readonly PacketDataProvider data;

        public RenameTeamRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(RenameTeamRequestPacket packet, int peerId)
        {
            Send(peerId, data.RenameTeam(packet));
        }
    }
}

