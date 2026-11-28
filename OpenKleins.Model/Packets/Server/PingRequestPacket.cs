using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 心跳请求
    /// </summary>
    [MessagePackObject]
    public sealed class PingRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "ping_request";

        [Key(2)]
        public long ClientTime { get; set; }
    }
}








