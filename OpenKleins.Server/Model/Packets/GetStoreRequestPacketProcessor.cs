using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetStoreRequestPacketProcessor : PacketProcessor<GetStoreRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetStoreRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetStoreRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildStore());
        }
    }
}

