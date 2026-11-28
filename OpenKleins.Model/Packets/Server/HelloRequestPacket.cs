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
        public override string TypeId { get; set; } = "hello_request";

        [Key(2)]
        public string ClientVersion { get; set; } = string.Empty;

        [Key(3)]
        public string Channel { get; set; } = string.Empty;

        [Key(4)]
        public int ProtocolVersion { get; set; }
    }
}








