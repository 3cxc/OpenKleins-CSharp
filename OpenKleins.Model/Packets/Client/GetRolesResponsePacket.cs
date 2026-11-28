using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 角色列表, 每个角色带等级, 天赋和皮肤
    /// </summary>
    [MessagePackObject]
    public sealed class GetRolesResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_roles_response";

        [Key(2)]
        public RoleSummary[] Roles { get; set; } = System.Array.Empty<RoleSummary>();
    }
}








