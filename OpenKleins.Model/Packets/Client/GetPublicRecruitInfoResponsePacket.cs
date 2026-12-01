using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetPublicRecruitInfoResponsePacket : Packet
    {
        [Key(0)]
        public PublicRecruitPlanSummary[] Plans { get; set; } = System.Array.Empty<PublicRecruitPlanSummary>();
    }
}
