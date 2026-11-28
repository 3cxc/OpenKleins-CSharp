using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理角色列表请求
    /// </summary>
    [GameCommand(1010)]
    internal sealed class RoleListPacketProcessor : ClientPacketProcessor
    {
        internal RoleListPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetRolesResponsePacket>(
                new GetRolesRequestPacket(),
                token).ConfigureAwait(false);

            return RoleResponseMapper.BuildList(result);
        }
    }
}
