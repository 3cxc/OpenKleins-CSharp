using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 舍友访募计划
    /// </summary>
    [MessagePackObject]
    public sealed class PublicRecruitPlanSummary
    {
        [Key(0)]
        public uint PlanId { get; set; }

        [Key(1)]
        public uint PlanState { get; set; }

        [Key(2)]
        public uint PlanType { get; set; }

        [Key(3)]
        public uint ExtraInput { get; set; }

        [Key(4)]
        public uint RecruitPlaceId { get; set; }

        [Key(5)]
        public string RecruitPlaceName { get; set; } = string.Empty;

        [Key(6)]
        public uint PoolId { get; set; }
    }
}
