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
        public override string TypeId { get; set; } = "login_response";

        [Key(2)]
        public PlayerProfile Player { get; set; } = new PlayerProfile();

        [Key(3)]
        public long ServerTime { get; set; }

        [Key(4)]
        public bool FirstLogin { get; set; }
    }
}








