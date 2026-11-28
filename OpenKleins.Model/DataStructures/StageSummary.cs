using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 关卡状态
    /// </summary>
    [MessagePackObject]
    public sealed class StageSummary
    {
        [Key(0)]
        public int Type { get; set; }

        [Key(1)]
        public int Chapter { get; set; }

        [Key(2)]
        public int Main { get; set; }

        [Key(3)]
        public int Minor { get; set; }

        [Key(4)]
        public int Score { get; set; }
    }
}







