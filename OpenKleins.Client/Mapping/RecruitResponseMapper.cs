using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 卡池信息响应映射, 把服务端的卡池列表转换成客户端卡池界面需要的字段
    /// </summary>
    internal static class RecruitResponseMapper
    {
        /// <summary>
        /// 生成卡池列表响应, 按顺序写入卡池信息与可抽取角色
        /// </summary>
        internal static byte[] BuildInfo(RecruitInfoResponsePacket response)
        {
            var body = new ProtoWriter();
            if (response?.Pools == null)
            {
                return body.ToArray();
            }

            for (var i = 0; i < response.Pools.Length; i++)
            {
                var pool = response.Pools[i];
                var data = new ProtoWriter();
                data.WriteVarint(1, (ulong)pool.PoolType);
                data.WriteVarint(2, (ulong)pool.PoolId);
                data.WriteString(3, pool.PoolName ?? string.Empty);
                data.WriteVarint(4, (ulong)pool.EndTime);
                data.WriteVarint(5, (ulong)pool.StartTime);

                if (pool.Roles != null)
                {
                    for (var r = 0; r < pool.Roles.Length; r++)
                    {
                        var role = new ProtoWriter();
                        role.WriteVarint(1, pool.Roles[r]);
                        data.WriteMessage(6, role);
                    }
                }

                body.WriteMessage(1, data);
            }

            return body.ToArray();
        }
    }
}
