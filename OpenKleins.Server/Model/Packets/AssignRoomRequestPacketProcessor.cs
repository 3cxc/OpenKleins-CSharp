using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class AssignRoomRequestPacketProcessor : PacketProcessor<AssignRoomRequestPacket>
    {
        private readonly PacketDataProvider data;

        public AssignRoomRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(AssignRoomRequestPacket packet, int peerId)
        {
            Send(peerId, data.AssignRoom(packet));
        }
    }
}

