using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理玩家中心数据查询
    /// </summary>
    internal sealed class GetPlayerCenterDataRequestPacketProcessor : PacketProcessor<GetPlayerCenterDataRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetPlayerCenterDataRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetPlayerCenterDataRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildPlayerCenter());
        }
    }
}
