using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理开始关卡请求，并生成带参战角色和 BattleUID 的 CSStageStartRes
    /// </summary>
    [GameCommand(1074)]
    internal sealed class StageStartPacketProcessor : ClientPacketProcessor
    {
        internal StageStartPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var type = 0;
            var chapter = 0;
            var main = 0;
            var minor = 0;

            foreach (var field in fields)
            {
                if (field.Field != 1)
                {
                    continue;
                }

                var stage = ProtoReader.ReadFields(field.Bytes);
                type = (int)ProtoReader.GetVarint(stage, 1, 0);
                chapter = (int)ProtoReader.GetVarint(stage, 2, 0);
                main = (int)ProtoReader.GetVarint(stage, 3, 0);
                minor = (int)ProtoReader.GetVarint(stage, 4, 0);
            }

            var request = new StageStartRequestPacket
            {
                GroupIndex = (int)ProtoReader.GetVarint(fields, 3, 0),
                Type = type,
                Chapter = chapter,
                Main = main,
                Minor = minor
            };

            var result = await Session.RequestAsync<StageStartResponsePacket>(request, token).ConfigureAwait(false);

            var startData = new ProtoWriter();
            startData.WriteVarint(1, (ulong)result.ServerTime);

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (result.Roles != null)
            {
                for (var i = 0; i < result.Roles.Length; i++)
                {
                    var role = new ProtoWriter();
                    RoleResponseMapper.WriteRoleData(role, result.Roles[i], now);
                    startData.WriteMessage(2, role);
                }
            }

            startData.WriteVarint(3, (ulong)result.BattleId);

            var body = new ProtoWriter();
            body.WriteMessage(1, startData);
            return body.ToArray();
        }
    }
}
