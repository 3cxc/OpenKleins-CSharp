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
        public override string TypeId { get; set; } = "error";

        [Key(2)]
        public int Code { get; set; }

        [Key(3)]
        public string Message { get; set; } = string.Empty;
    }
}








