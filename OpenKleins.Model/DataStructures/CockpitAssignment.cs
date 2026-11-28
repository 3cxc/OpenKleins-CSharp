using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 主控室工位分配
    /// </summary>
    [MessagePackObject]
    public sealed class CockpitAssignment
    {
        [Key(0)]
        public uint Position { get; set; }

        [Key(1)]
        public uint RoleId { get; set; }
    }
}
