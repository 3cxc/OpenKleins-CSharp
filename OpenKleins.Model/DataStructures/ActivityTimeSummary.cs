using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    [MessagePackObject]
    public sealed class ActivityTimeSummary
    {
        [Key(0)]
        public uint TimeId { get; set; }

        [Key(1)]
        public uint State { get; set; }

        [Key(2)]
        public uint ActivityType { get; set; }
    }
}
