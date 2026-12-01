using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class HeroBuyResponsePacket : Packet
    {
        [Key(0)]
        public RecruitRoleSummary[] Roles { get; set; } = System.Array.Empty<RecruitRoleSummary>();

        [Key(1)]
        public uint PoolId { get; set; }
    }
}
