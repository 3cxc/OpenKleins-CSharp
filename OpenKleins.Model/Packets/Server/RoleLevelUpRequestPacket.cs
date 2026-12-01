using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 角色等级提升请求
    /// </summary>
    [MessagePackObject]
    public sealed class RoleLevelUpRequestPacket : Packet
    {
        [Key(0)]
        public uint RoleId { get; set; }

        [Key(1)]
        public int MaterialCount { get; set; }
    }
}
