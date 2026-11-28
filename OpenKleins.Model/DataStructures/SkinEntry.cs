using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 角色皮肤
    /// </summary>
    [MessagePackObject]
    public sealed class SkinEntry
    {
        [Key(0)]
        public uint RoleId { get; set; }

        [Key(1)]
        public uint SkinId { get; set; }
    }
}







