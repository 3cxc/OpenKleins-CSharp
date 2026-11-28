using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class RoleLevelUpRequestPacketProcessor : PacketProcessor<RoleLevelUpRequestPacket>
    {
        private readonly PacketDataProvider data;

        public RoleLevelUpRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(RoleLevelUpRequestPacket packet, int peerId)
        {
            Send(peerId, data.LevelUpRole(packet.RoleId, packet.MaterialCount));
        }
    }
}

