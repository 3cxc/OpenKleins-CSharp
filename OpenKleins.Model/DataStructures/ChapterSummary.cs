using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 章节开放状态
    /// </summary>
    [MessagePackObject]
    public sealed class ChapterSummary
    {
        [Key(0)]
        public int Type { get; set; }

        [Key(1)]
        public int Chapter { get; set; }

        [Key(2)]
        public bool IsOpen { get; set; }
    }
}







