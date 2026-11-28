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
        public override string TypeId { get; set; } = "role_level_up_request";

        [Key(2)]
        public uint RoleId { get; set; }

        [Key(3)]
        public int MaterialCount { get; set; }
    }
}

