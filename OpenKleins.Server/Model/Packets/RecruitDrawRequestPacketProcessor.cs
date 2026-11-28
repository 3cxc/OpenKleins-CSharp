using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理抽卡请求
    /// </summary>
    internal sealed class RecruitDrawRequestPacketProcessor : PacketProcessor<RecruitDrawRequestPacket>
    {
        public RecruitDrawRequestPacketProcessor(LiteNetLibServerService network)
            : base(network)
        {
        }

        protected override void Handle(RecruitDrawRequestPacket packet, int peerId)
        {
            Send(peerId, new RecruitDrawResponsePacket());
        }
    }
}

