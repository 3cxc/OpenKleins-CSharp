using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理更换皮肤请求
    /// </summary>
    internal sealed class SetSkinRequestPacketProcessor : PacketProcessor<SetSkinRequestPacket>
    {
        private readonly PacketDataProvider data;

        public SetSkinRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(SetSkinRequestPacket packet, int peerId)
        {
            Send(peerId, new SetSkinResponsePacket { Success = data.SetSkin(packet.RoleId, packet.SkinId) });
        }
    }
}

