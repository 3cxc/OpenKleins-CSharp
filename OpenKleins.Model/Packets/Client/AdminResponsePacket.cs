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
        public override string TypeId { get; set; } = "admin_response";

        [Key(2)]
        public bool Success { get; set; }

        [Key(3)]
        public string Message { get; set; } = string.Empty;
    }
}









