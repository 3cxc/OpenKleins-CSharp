using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 玩家基础资料
    /// </summary>
    [MessagePackObject]
    public sealed class PlayerProfile
    {
        [Key(0)]
        public uint Id { get; set; }

        [Key(1)]
        public string Name { get; set; } = string.Empty;

        [Key(2)]
        public uint Level { get; set; }

        [Key(3)]
        public long Exp { get; set; }

        [Key(4)]
        public int Energy { get; set; }

        [Key(5)]
        public long Diamond { get; set; }

        [Key(6)]
        public long Gold { get; set; }

        [Key(7)]
        public long Copper { get; set; }
    }
}







