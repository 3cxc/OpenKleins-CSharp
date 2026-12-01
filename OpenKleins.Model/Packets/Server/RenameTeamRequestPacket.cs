using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 修改编队名称
    /// </summary>
    [MessagePackObject]
    public sealed class RenameTeamRequestPacket : Packet
    {
        [Key(0)]
        public int GroupIndex { get; set; }

        [Key(1)]
        public string Name { get; set; } = string.Empty;
    }
}
