using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 编队响应映射, 把服务端的队伍数据转换成客户端编队界面需要的字段
    /// </summary>
    internal static class HeroGroupResponseMapper
    {
        /// <summary>
        /// 生成编队列表响应, 按顺序写入每个队伍及其成员
        /// </summary>
        internal static byte[] Build(GetTeamsResponsePacket response)
        {
            var body = new ProtoWriter();
            if (response?.Teams == null)
            {
                return body.ToArray();
            }

            for (var i = 0; i < response.Teams.Length; i++)
            {
                var team = response.Teams[i];
                var group = new ProtoWriter();
                group.WriteString(1, team.Name ?? string.Empty);
                group.WriteVarint(2, (ulong)(team.Index > 0 ? team.Index - 1 : i));
                group.WriteVarint(3, (ulong)team.MaxMemberCount);
                if (team.Members != null)
                {
                    for (var m = 0; m < team.Members.Length; m++)
                    {
                        var member = new ProtoWriter();
                        member.WriteVarint(1, team.Members[m].RoleId);
                        member.WriteVarint(2, team.Members[m].TalentId);
                        group.WriteMessage(4, member);
                    }
                }

                body.WriteMessage(1, group);
            }

            return body.ToArray();
        }
    }
}
