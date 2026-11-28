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
        public override string TypeId { get; set; } = "rename_team_request";

        [Key(2)]
        public int GroupIndex { get; set; }

        [Key(3)]
        public string Name { get; set; } = string.Empty;
    }
}

