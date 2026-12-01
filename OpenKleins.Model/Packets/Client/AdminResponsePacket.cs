using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 管理操作的结果
    /// </summary>
    [MessagePackObject]
    public sealed class AdminResponsePacket : Packet
    {
        [Key(0)]
        public bool Success { get; set; }

        [Key(1)]
        public string Message { get; set; } = string.Empty;
    }
}
