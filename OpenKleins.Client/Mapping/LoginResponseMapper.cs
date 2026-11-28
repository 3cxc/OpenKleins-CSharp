using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 登录响应映射, 把玩家档案和服务器时间转换成客户端登录界面需要的字段
    /// </summary>
    internal static class LoginResponseMapper
    {
        /// <summary>
        /// 生成登录响应, 写入玩家属性与服务器时间
        /// </summary>
        internal static byte[] Build(LoginResponsePacket response)
        {
            var actor = new ProtoWriter();
            var player = response.Player ?? new PlayerProfile();
            actor.WriteVarint(1, player.Id);
            actor.WriteString(2, player.Name ?? string.Empty);
            actor.WriteInt32(3, player.Energy);
            actor.WriteInt32(4, 0);
            actor.WriteInt32(5, ClampToUInt(player.Diamond));
            actor.WriteInt32(6, ClampToUInt(player.Gold));
            actor.WriteInt32(7, ClampToUInt(player.Copper));

            var assistant = new ProtoWriter();
            assistant.WriteVarint(1, 0);
            assistant.WriteVarint(2, 0);
            actor.WriteMessage(8, assistant);

            actor.WriteInt32(10, (int)player.Level);
            actor.WriteInt32(11, ClampToUInt(player.Exp));
            actor.WriteInt32(12, 0);
            actor.WriteBool(13, false);

            var body = new ProtoWriter();
            body.WriteMessage(1, actor);
            body.WriteVarint(2, (ulong)response.ServerTime);
            body.WriteInt32(3, 1);
            body.WriteVarint(8, (ulong)response.ServerTime);
            body.WriteBool(9, true);
            body.WriteVarint(10, 0);
            return body.ToArray();
        }

        private static int ClampToUInt(long value)
        {
            if (value <= 0)
            {
                return 0;
            }

            if (value > uint.MaxValue)
            {
                return int.MaxValue;
            }

            return (int)value;
        }
    }
}
