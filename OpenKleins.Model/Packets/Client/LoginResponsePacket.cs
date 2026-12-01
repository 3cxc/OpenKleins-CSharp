using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 登录结果, 返回玩家资料和服务器时间
    /// </summary>
    [MessagePackObject]
    public sealed class LoginResponsePacket : Packet
    {
        [Key(0)]
        public PlayerProfile Player { get; set; } = new PlayerProfile();

        [Key(1)]
        public long ServerTime { get; set; }

        [Key(2)]
        public bool FirstLogin { get; set; }
    }
}
