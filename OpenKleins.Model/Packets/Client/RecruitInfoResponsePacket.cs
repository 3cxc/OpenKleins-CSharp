using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 卡池列表
    /// </summary>
    [MessagePackObject]
    public sealed class RecruitInfoResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "recruit_info_response";

        [Key(2)]
        public RecruitPoolSummary[] Pools { get; set; } = System.Array.Empty<RecruitPoolSummary>();
    }
}








