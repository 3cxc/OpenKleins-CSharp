using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 角色响应映射, 供角色列表与角色升级两类回包共用同一套字段映射
    /// </summary>
    internal static class RoleResponseMapper
    {
        /// <summary>
        /// 生成角色列表响应, 逐个写入角色的属性与天赋
        /// </summary>
        internal static byte[] BuildList(GetRolesResponsePacket response)
        {
            var body = new ProtoWriter();
            if (response?.Roles == null)
            {
                return body.ToArray();
            }

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            for (var i = 0; i < response.Roles.Length; i++)
            {
                var data = new ProtoWriter();
                WriteRoleData(data, response.Roles[i], now);
                body.WriteMessage(2, data);
            }

            return body.ToArray();
        }

        /// <summary>
        /// 写入单个角色的属性与天赋字段
        /// </summary>
        internal static void WriteRoleData(ProtoWriter data, RoleSummary role, long now)
        {
            data.WriteVarint(1, role.Id);
            data.WriteInt32(2, (int)role.Level);
            data.WriteInt32(3, (int)role.Exp);
            data.WriteInt32(4, (int)role.Strength);
            data.WriteInt32(5, (int)role.Potential);
            WriteTalents(data, role);
            data.WriteVarint(7, (ulong)now);
            data.WriteInt32(9, 0);
            data.WriteInt32(12, (int)role.Ability);
            data.WriteInt32(17, (int)role.Skin);
        }

        private static void WriteTalents(ProtoWriter data, RoleSummary role)
        {
            var ranks = role.TalentRanks;
            var steps = role.TalentSteps;
            if (ranks == null || ranks.Length == 0)
            {
                return;
            }

            for (var i = 0; i < ranks.Length; i++)
            {
                var talent = new ProtoWriter();
                talent.WriteVarint(1, (ulong)ranks[i]);
                var step = steps != null && i < steps.Length ? steps[i] : 1;
                talent.WriteVarint(2, (ulong)(step <= 0 ? 1 : step));
                data.WriteMessage(6, talent);
            }
        }
    }
}
