using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 编队成员
    /// </summary>
    [MessagePackObject]
    public sealed class TeamMember
    {
        [Key(0)]
        public uint RoleId { get; set; }

        [Key(1)]
        public uint TalentId { get; set; }
    }
}







