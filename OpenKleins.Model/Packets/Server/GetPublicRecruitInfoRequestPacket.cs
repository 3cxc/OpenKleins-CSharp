using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetPublicRecruitInfoRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_public_recruit_info_request";
    }
}

