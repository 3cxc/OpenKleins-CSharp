using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 角色展示数据
    /// </summary>
    [MessagePackObject]
    public sealed class RoleSummary
    {
        [Key(0)]
        public uint Id { get; set; }

        [Key(1)]
        public uint Level { get; set; }

        [Key(2)]
        public uint Exp { get; set; }

        [Key(3)]
        public uint Strength { get; set; }

        [Key(4)]
        public uint Potential { get; set; }

        [Key(5)]
        public uint Ability { get; set; }

        [Key(6)]
        public uint Skin { get; set; }

        [Key(7)]
        public int[] TalentRanks { get; set; } = System.Array.Empty<int>();

        [Key(8)]
        public int[] TalentSteps { get; set; } = System.Array.Empty<int>();
    }
}







