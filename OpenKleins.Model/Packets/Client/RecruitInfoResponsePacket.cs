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
        [Key(0)]
        public RecruitPoolSummary[] Pools { get; set; } = System.Array.Empty<RecruitPoolSummary>();
    }
}
