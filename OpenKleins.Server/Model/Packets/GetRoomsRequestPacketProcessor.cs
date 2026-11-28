using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetRoomsRequestPacketProcessor : PacketProcessor<GetRoomsRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetRoomsRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetRoomsRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildRooms());
        }
    }
}

