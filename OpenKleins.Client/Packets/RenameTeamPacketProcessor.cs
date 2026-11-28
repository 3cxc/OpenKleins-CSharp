using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理编队重命名请求，保存后返回空响应
    /// </summary>
    [GameCommand(1056)]
    internal sealed class RenameTeamPacketProcessor : ClientPacketProcessor
    {
        internal RenameTeamPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var request = new RenameTeamRequestPacket
            {
                GroupIndex = (int)ProtoReader.GetVarint(fields, 1, 0),
                Name = ProtoReader.GetString(fields, 2)
            };

            await Session.RequestAsync<TeamOperationResponsePacket>(request, token).ConfigureAwait(false);
            return Array.Empty<byte>();
        }
    }
}
