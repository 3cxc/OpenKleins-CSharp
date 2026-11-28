using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理编队请求，拉取队伍数据并生成编队响应
    /// </summary>
    [GameCommand(1054)]
    internal sealed class HeroGroupPacketProcessor : ClientPacketProcessor
    {
        internal HeroGroupPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetTeamsResponsePacket>(
                new GetTeamsRequestPacket(),
                token).ConfigureAwait(false);

            return HeroGroupResponseMapper.Build(result);
        }
    }
}
