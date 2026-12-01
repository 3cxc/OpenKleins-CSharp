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
        [Key(0)]
        public int Action { get; set; }

        [Key(1)]
        public string Text { get; set; } = string.Empty;

        [Key(2)]
        public uint TargetId { get; set; }

        [Key(3)]
        public int Count { get; set; }
    }
}
