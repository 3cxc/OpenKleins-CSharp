using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetTaskTypesRequestPacketProcessor : PacketProcessor<GetTaskTypesRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetTaskTypesRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetTaskTypesRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildTaskTypes());
        }
    }
}

