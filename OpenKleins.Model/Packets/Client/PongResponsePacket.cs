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
        [Key(0)]
        public long ClientTime { get; set; }

        [Key(1)]
        public long ServerTime { get; set; }
    }
}
