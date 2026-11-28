using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 关卡和章节状态, 客户端据此判断解锁
    /// </summary>
    [MessagePackObject]
    public sealed class GetStagesResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_stages_response";

        [Key(2)]
        public StageSummary[] Stages { get; set; } = System.Array.Empty<StageSummary>();

        [Key(3)]
        public StageSummary LastStage { get; set; } = new StageSummary();

        [Key(4)]
        public ChapterSummary[] Chapters { get; set; } = System.Array.Empty<ChapterSummary>();
    }
}








