using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetPublicRecruitInfoResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_public_recruit_info_response";

        [Key(2)]
        public PublicRecruitPlanSummary[] Plans { get; set; } = System.Array.Empty<PublicRecruitPlanSummary>();
    }
}

