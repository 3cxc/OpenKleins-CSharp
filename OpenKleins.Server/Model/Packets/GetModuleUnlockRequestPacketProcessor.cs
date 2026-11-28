using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetModuleUnlockRequestPacketProcessor : PacketProcessor<GetModuleUnlockRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetModuleUnlockRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetModuleUnlockRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildModuleUnlocks());
        }
    }
}

