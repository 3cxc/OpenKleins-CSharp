using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 抽卡获得的角色
    /// </summary>
    [MessagePackObject]
    public sealed class RecruitRoleSummary
    {
        [Key(0)]
        public uint RoleId { get; set; }

        [Key(1)]
        public int GainType { get; set; }
    }
}







