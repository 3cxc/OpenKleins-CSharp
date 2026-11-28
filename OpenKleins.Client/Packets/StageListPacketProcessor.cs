using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理关卡列表请求
    /// </summary>
    [GameCommand(1068)]
    internal sealed class StageListPacketProcessor : ClientPacketProcessor
    {
        internal StageListPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetStagesResponsePacket>(
                new GetStagesRequestPacket(),
                token).ConfigureAwait(false);

            return StageListResponseMapper.Build(result);
        }
    }
}
