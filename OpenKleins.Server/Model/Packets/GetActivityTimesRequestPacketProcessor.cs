using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetActivityTimesRequestPacketProcessor : PacketProcessor<GetActivityTimesRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetActivityTimesRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetActivityTimesRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildActivityTimes());
        }
    }
}

