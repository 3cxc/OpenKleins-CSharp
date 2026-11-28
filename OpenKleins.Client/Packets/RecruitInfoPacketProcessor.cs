using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理卡池信息请求，返回服务端全部卡池
    /// </summary>
    [GameCommand(1168)]
    internal sealed class RecruitInfoPacketProcessor : ClientPacketProcessor
    {
        internal RecruitInfoPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<RecruitInfoResponsePacket>(
                new RecruitInfoRequestPacket(),
                token).ConfigureAwait(false);
            return RecruitResponseMapper.BuildInfo(result);
        }
    }
}
