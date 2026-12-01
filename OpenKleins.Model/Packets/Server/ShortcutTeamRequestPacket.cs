using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 用角色列表快速覆盖编队
    /// </summary>
    [MessagePackObject]
    public sealed class ShortcutTeamRequestPacket : Packet
    {
        [Key(0)]
        public int GroupIndex { get; set; }

        [Key(1)]
        public TeamMember[] Members { get; set; } = System.Array.Empty<TeamMember>();
    }
}
