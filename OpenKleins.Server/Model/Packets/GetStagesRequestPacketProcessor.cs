using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理关卡列表请求
    /// </summary>
    internal sealed class GetStagesRequestPacketProcessor : PacketProcessor<GetStagesRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetStagesRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetStagesRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildStages());
        }
    }
}

