using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 编队展示数据
    /// </summary>
    [MessagePackObject]
    public sealed class TeamSummary
    {
        [Key(0)]
        public int Index { get; set; }

        [Key(1)]
        public string Name { get; set; } = string.Empty;

        [Key(2)]
        public TeamMember[] Members { get; set; } = System.Array.Empty<TeamMember>();

        [Key(3)]
        public int MaxMemberCount { get; set; }
    }
}







