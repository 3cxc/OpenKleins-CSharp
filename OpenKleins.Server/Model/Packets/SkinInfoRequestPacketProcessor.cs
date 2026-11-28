using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理皮肤信息请求
    /// </summary>
    internal sealed class SkinInfoRequestPacketProcessor : PacketProcessor<SkinInfoRequestPacket>
    {
        private readonly PacketDataProvider data;

        public SkinInfoRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(SkinInfoRequestPacket packet, int peerId)
        {
            Send(peerId, new SkinInfoResponsePacket { Skins = data.BuildSkins() });
        }
    }
}

