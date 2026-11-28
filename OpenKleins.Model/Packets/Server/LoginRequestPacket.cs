using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 登录请求, 携带账号和设备标识
    /// </summary>
    [MessagePackObject]
    public sealed class LoginRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "login_request";

        [Key(2)]
        public string Account { get; set; } = string.Empty;

        [Key(3)]
        public string UserId { get; set; } = string.Empty;

        [Key(4)]
        public string Device { get; set; } = string.Empty;

        [Key(5)]
        public string ClientVersion { get; set; } = string.Empty;
    }
}









