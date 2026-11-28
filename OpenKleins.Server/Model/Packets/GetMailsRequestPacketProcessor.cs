using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理历史邮件列表请求
    /// </summary>
    internal sealed class GetMailsRequestPacketProcessor : PacketProcessor<GetMailsRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetMailsRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetMailsRequestPacket packet, int peerId)
        {
            Send(peerId, data.BuildMails());
        }
    }
}

