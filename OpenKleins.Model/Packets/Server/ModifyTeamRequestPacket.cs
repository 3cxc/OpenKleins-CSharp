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
        [Key(0)]
        public int GroupIndex { get; set; }

        [Key(1)]
        public int SlotIndex { get; set; }

        [Key(2)]
        public int ModifyType { get; set; }

        [Key(3)]
        public uint HeroId { get; set; }

        [Key(4)]
        public uint TalentId { get; set; }
    }
}
