using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 服务端主动推送的消息
    /// </summary>
    [MessagePackObject]
    public sealed class PushPacket : Packet
    {
        public override string TypeId { get; set; } = "push";

        [Key(2)]
        public int MessageType { get; set; }

        [Key(3)]
        public byte[] Payload { get; set; } = System.Array.Empty<byte>();
    }
}









