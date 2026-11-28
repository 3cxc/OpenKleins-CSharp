using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理角色列表请求
    /// </summary>
    internal sealed class GetRolesRequestPacketProcessor : PacketProcessor<GetRolesRequestPacket>
    {
        private readonly PacketDataProvider data;

        public GetRolesRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(GetRolesRequestPacket packet, int peerId)
        {
            Send(peerId, new GetRolesResponsePacket { Roles = data.BuildRoles() });
        }
    }
}

