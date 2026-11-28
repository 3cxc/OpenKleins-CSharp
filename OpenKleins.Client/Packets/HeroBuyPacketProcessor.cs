using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理抽卡请求并返回抽卡结果
    /// </summary>
    [GameCommand(1046)]
    internal sealed class HeroBuyPacketProcessor : ClientPacketProcessor
    {
        internal HeroBuyPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var request = new HeroBuyRequestPacket
            {
                Times = (uint)ProtoReader.GetVarint(fields, 1, 1),
                PoolId = (uint)ProtoReader.GetVarint(fields, 2, 0)
            };

            var result = await Session.RequestAsync<HeroBuyResponsePacket>(request, token).ConfigureAwait(false);

            var body = new ProtoWriter();
            if (result.Roles != null)
            {
                for (var i = 0; i < result.Roles.Length; i++)
                {
                    var role = new ProtoWriter();
                    role.WriteVarint(1, result.Roles[i].RoleId);
                    role.WriteVarint(2, (ulong)result.Roles[i].GainType);
                    body.WriteMessage(1, role);
                }
            }

            body.WriteVarint(3, result.PoolId);
            return body.ToArray();
        }
    }
}
