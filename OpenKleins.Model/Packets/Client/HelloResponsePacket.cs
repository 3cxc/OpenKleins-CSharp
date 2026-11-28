using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 握手结果, 返回服务端版本和渠道
    /// </summary>
    [MessagePackObject]
    public sealed class HelloResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "hello_response";

        [Key(2)]
        public string ServerVersion { get; set; } = string.Empty;

        [Key(3)]
        public int ProtocolVersion { get; set; }

        [Key(4)]
        public string Channel { get; set; } = string.Empty;
    }
}









