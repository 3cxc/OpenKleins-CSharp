using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    [MessagePackObject]
    public sealed class TaskSummary
    {
        [Key(0)]
        public uint Id { get; set; }

        [Key(1)]
        public uint TaskType { get; set; }

        [Key(2)]
        public uint AwardFlag { get; set; }

        [Key(3)]
        public uint Count { get; set; }

        [Key(4)]
        public uint FinishCount { get; set; }
    }
}
