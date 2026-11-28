
namespace OpenKleins.Server.Model.DataStructures.Team
{
    /// <summary>
    /// 编队存档数据
    /// </summary>
    public sealed class TeamState
    {
        public int Index { get; set; }
        public string Name { get; set; } = string.Empty;
        public TeamMemberState[] Members { get; set; } = Array.Empty<TeamMemberState>();
    }
}









