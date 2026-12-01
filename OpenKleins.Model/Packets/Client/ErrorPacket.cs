using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 错误结果
    /// </summary>
    [MessagePackObject]
    public sealed class ErrorPacket : Packet
    {
        [Key(0)]
        public int Code { get; set; }

        [Key(1)]
        public string Message { get; set; } = string.Empty;
    }
}
