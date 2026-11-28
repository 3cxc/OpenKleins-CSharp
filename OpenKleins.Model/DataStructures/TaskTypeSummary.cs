using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    [MessagePackObject]
    public sealed class TaskTypeSummary
    {
        [Key(0)]
        public uint TaskType { get; set; }

        [Key(1)]
        public uint Step { get; set; }

        [Key(2)]
        public uint AwardFlag { get; set; }

        [Key(3)]
        public TaskSummary[] Tasks { get; set; } = System.Array.Empty<TaskSummary>();

        [Key(4)]
        public uint ActivityTag { get; set; }

        [Key(5)]
        public uint ActivityAwardFlag { get; set; }
    }
}
