namespace OpenKleins.Server.Model.DataStructures.Role
{
    /// <summary>
    /// 角色存档数据
    /// </summary>
    public sealed class RoleState
    {
        public uint Id { get; set; }
        public uint Level { get; set; } = 1;
        public uint Exp { get; set; }
        public uint Strength { get; set; }
        public uint Potential { get; set; }
        public uint Ability { get; set; } = 1;
        public uint Skin { get; set; }
        public int[] TalentRanks { get; set; } = Array.Empty<int>();
        public int[] TalentSteps { get; set; } = Array.Empty<int>();
    }
}







