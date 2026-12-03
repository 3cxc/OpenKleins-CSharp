using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 握手请求, 携带客户端版本和渠道
    /// </summary>
    [MessagePackObject]
    public sealed class HelloRequestPacket : Packet
    {
        [Key(0)]
        public string ClientVersion { get; set; } = string.Empty;

        [Key(1)]
        public string Channel { get; set; } = string.Empty;

        [Key(2)]
        public int ProtocolVersion { get; set; }

        [Key(3)]
        public string GameBuild { get; set; } = string.Empty;
    }
}
