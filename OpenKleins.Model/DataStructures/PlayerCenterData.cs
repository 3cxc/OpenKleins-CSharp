using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 玩家中心展示数据
    /// </summary>
    [MessagePackObject]
    public sealed class PlayerCenterData
    {
        [Key(0)]
        public ulong AccId { get; set; }

        [Key(1)]
        public string Name { get; set; } = string.Empty;

        [Key(2)]
        public uint HeadId { get; set; }

        [Key(3)]
        public string SignStr { get; set; } = string.Empty;

        [Key(4)]
        public uint CreateTm { get; set; }

        [Key(5)]
        public uint RoleNum { get; set; }

        [Key(6)]
        public uint HeadFrameId { get; set; }

        [Key(7)]
        public uint AchievementNum { get; set; }

        [Key(8)]
        public uint[] Honors { get; set; } = System.Array.Empty<uint>();
    }
}
