using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 抽卡结果, 返回获得的角色和更新后的角色列表
    /// </summary>
    [MessagePackObject]
    public sealed class RecruitDrawResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "recruit_draw_response";

        [Key(2)]
        public RecruitRoleSummary[] Roles { get; set; } = System.Array.Empty<RecruitRoleSummary>();

        [Key(3)]
        public RoleSummary[] UpdatedRoles { get; set; } = System.Array.Empty<RoleSummary>();
    }
}








