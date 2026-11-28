using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class HeroBuyResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "hero_buy_response";

        [Key(2)]
        public RecruitRoleSummary[] Roles { get; set; } = System.Array.Empty<RecruitRoleSummary>();

        [Key(3)]
        public uint PoolId { get; set; }
    }
}

