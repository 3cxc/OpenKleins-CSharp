using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 心跳结果
    /// </summary>
    [MessagePackObject]
    public sealed class PongResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "pong_response";

        [Key(2)]
        public long ClientTime { get; set; }

        [Key(3)]
        public long ServerTime { get; set; }
    }
}








