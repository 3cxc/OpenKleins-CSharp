using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 管理操作, 目前用于重置存档和解锁角色
    /// </summary>
    [MessagePackObject]
    public sealed class AdminRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "admin_request";

        [Key(2)]
        public int Action { get; set; }

        [Key(3)]
        public string Text { get; set; } = string.Empty;

        [Key(4)]
        public uint TargetId { get; set; }

        [Key(5)]
        public int Count { get; set; }
    }
}










