using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 修改编队成员
    /// </summary>
    [MessagePackObject]
    public sealed class ModifyTeamRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "modify_team_request";

        [Key(2)]
        public int GroupIndex { get; set; }

        [Key(3)]
        public int SlotIndex { get; set; }

        [Key(4)]
        public int ModifyType { get; set; }

        [Key(5)]
        public uint HeroId { get; set; }

        [Key(6)]
        public uint TalentId { get; set; }
    }
}

