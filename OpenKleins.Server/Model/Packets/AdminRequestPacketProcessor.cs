using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理管理操作
    /// </summary>
    internal sealed class AdminRequestPacketProcessor : PacketProcessor<AdminRequestPacket>
    {
        private readonly PacketDataProvider data;

        public AdminRequestPacketProcessor(LiteNetLibServerService network, PacketDataProvider data)
            : base(network)
        {
            this.data = data;
        }

        protected override void Handle(AdminRequestPacket packet, int peerId)
        {
            var success = true;
            var message = string.Empty;
            switch (packet.Action)
            {
                case 0:
                    data.Reset();
                    message = "存档已重置";
                    break;
                case 1:
                    success = data.UnlockAllRoles();
                    message = success ? "已解锁全部角色" : "配置表未就绪";
                    break;
                case 2:
                    success = data.GrantItem(packet.TargetId, packet.Count);
                    message = success ? "道具已发放" : "数量非法";
                    break;
                case 3:
                    data.SetLevel(packet.TargetId);
                    message = "等级已修改";
                    break;
                case 4:
                    success = data.UnlockAllStages();
                    message = success ? "已解锁全部关卡" : "配置表未就绪";
                    break;
                default:
                    success = false;
                    message = "未知操作";
                    break;
            }

            Send(peerId, new AdminResponsePacket { Success = success, Message = message });
        }
    }
}

