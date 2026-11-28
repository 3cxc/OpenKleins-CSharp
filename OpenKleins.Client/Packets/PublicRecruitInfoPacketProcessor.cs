using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理舍友访募信息查询
    /// </summary>
    [GameCommand(1185)]
    internal sealed class PublicRecruitInfoPacketProcessor : ClientPacketProcessor
    {
        internal PublicRecruitInfoPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetPublicRecruitInfoResponsePacket>(
                new GetPublicRecruitInfoRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            if (result.Plans != null)
            {
                for (var i = 0; i < result.Plans.Length; i++)
                {
                    var plan = result.Plans[i];
                    var item = new ProtoWriter();
                    item.WriteVarint(1, plan.PlanState);
                    item.WriteVarint(3, plan.ExtraInput);
                    item.WriteVarint(7, plan.PlanId);
                    item.WriteVarint(8, plan.PlanType);

                    var place = new ProtoWriter();
                    place.WriteVarint(1, plan.RecruitPlaceId);
                    place.WriteString(3, plan.RecruitPlaceName ?? string.Empty);
                    place.WriteVarint(4, plan.PoolId);
                    item.WriteMessage(6, place);
                    body.WriteMessage(1, item);
                }
            }

            return body.ToArray();
        }
    }
}
