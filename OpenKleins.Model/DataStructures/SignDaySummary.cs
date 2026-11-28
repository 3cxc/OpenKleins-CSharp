using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    [MessagePackObject]
    public sealed class SignDaySummary
    {
        [Key(0)]
        public uint Day { get; set; }

        [Key(1)]
        public uint Signed { get; set; }

        [Key(2)]
        public uint ItemId { get; set; }

        [Key(3)]
        public uint ItemCount { get; set; }
    }
}
