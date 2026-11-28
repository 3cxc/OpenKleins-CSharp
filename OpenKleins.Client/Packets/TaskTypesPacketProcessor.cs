using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理任务类型请求，返回主线任务类型数据
    /// </summary>
    [GameCommand(1110)]
    internal sealed class TaskTypesPacketProcessor : ClientPacketProcessor
    {
        internal TaskTypesPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetTaskTypesResponsePacket>(
                new GetTaskTypesRequestPacket(),
                token).ConfigureAwait(false);
            return TaskResponseMapper.BuildTypes(result);
        }
    }
}
