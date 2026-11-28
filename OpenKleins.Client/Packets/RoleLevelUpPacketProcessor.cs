using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理角色升级请求
    /// </summary>
    [GameCommand(1026)]
    internal sealed class RoleLevelUpPacketProcessor : ClientPacketProcessor
    {
        internal RoleLevelUpPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var roleId = (uint)ProtoReader.GetVarint(fields, 1, 0);
            var materialCount = 0;
            foreach (var field in fields)
            {
                if (field.Field != 2)
                {
                    continue;
                }

                var item = ProtoReader.ReadFields(field.Bytes);
                materialCount += (int)ProtoReader.GetVarint(item, 2, 0);
            }

            var result = await Session.RequestAsync<RoleLevelUpResponsePacket>(
                new RoleLevelUpRequestPacket { RoleId = roleId, MaterialCount = materialCount },
                token).ConfigureAwait(false);

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var gameData = new ProtoWriter();
            if (result?.Role != null)
            {
                var role = new ProtoWriter();
                RoleResponseMapper.WriteRoleData(role, result.Role, now);
                gameData.WriteMessage(5, role);
            }

            var body = new ProtoWriter();
            body.WriteVarint(2, roleId);
            body.WriteMessage(3, gameData);
            return body.ToArray();
        }
    }
}
