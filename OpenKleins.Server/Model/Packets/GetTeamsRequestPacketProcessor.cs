using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理编队列表请求
    /// </summary>
    internal sealed class GetTeamsRequestPacketProcessor : PacketProcessor<GetTeamsRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetTeamsRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetTeamsRequestPacket packet, int peerId)
        {
            Send(peerId, new GetTeamsResponsePacket { Teams = data.BuildTeams() });
        }
    }
}

