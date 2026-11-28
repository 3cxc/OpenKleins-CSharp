using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 限时活动时间
    /// </summary>
    [MessagePackObject]
    public sealed class LimitActivityTimeSummary
    {
        [Key(0)]
        public uint TimeId { get; set; }

        [Key(1)]
        public uint State { get; set; }

        [Key(2)]
        public uint ActivityType { get; set; }

        [Key(3)]
        public long PartAStartTime { get; set; }

        [Key(4)]
        public long PartAEndTime { get; set; }

        [Key(5)]
        public long PartBStartTime { get; set; }

        [Key(6)]
        public long PartBEndTime { get; set; }
    }
}
