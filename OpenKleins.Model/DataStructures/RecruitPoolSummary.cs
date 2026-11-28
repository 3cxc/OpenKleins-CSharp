using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 卡池信息
    /// </summary>
    [MessagePackObject]
    public sealed class RecruitPoolSummary
    {
        [Key(0)]
        public int PoolType { get; set; }

        [Key(1)]
        public int PoolId { get; set; }

        [Key(2)]
        public string PoolName { get; set; } = string.Empty;

        [Key(3)]
        public long StartTime { get; set; }

        [Key(4)]
        public long EndTime { get; set; }

        [Key(5)]
        public uint[] Roles { get; set; } = System.Array.Empty<uint>();
    }
}







