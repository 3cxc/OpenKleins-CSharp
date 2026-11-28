using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理工位查询，生成 CSGetCockpitRes
    /// </summary>
    [GameCommand(1217)]
    internal sealed class GetCockpitPacketProcessor : ClientPacketProcessor
    {
        internal GetCockpitPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetCockpitResponsePacket>(
                new GetCockpitRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            if (result.Assignments != null)
            {
                for (var i = 0; i < result.Assignments.Length; i++)
                {
                    var item = new ProtoWriter();
                    item.WriteVarint(1, result.Assignments[i].Position);
                    item.WriteVarint(2, result.Assignments[i].RoleId);
                    body.WriteMessage(2, item);
                }
            }

            return body.ToArray();
        }
    }
}
