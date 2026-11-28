using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取卡池信息的请求
    /// </summary>
    [MessagePackObject]
    public sealed class RecruitInfoRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "recruit_info_request";

    }
}








