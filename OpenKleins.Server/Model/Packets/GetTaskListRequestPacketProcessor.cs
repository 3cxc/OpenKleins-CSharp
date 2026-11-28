using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    internal sealed class GetTaskListRequestPacketProcessor : PacketProcessor<GetTaskListRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetTaskListRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetTaskListRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildTaskList(packet.TaskType, packet.Param));
        }
    }
}

