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
        public override string TypeId { get; set; } = "shortcut_team_request";

        [Key(2)]
        public int GroupIndex { get; set; }

        [Key(3)]
        public TeamMember[] Members { get; set; } = System.Array.Empty<TeamMember>();
    }
}

