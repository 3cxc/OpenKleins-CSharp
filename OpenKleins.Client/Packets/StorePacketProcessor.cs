using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理背包请求，拉取服务端道具并生成 CSGetStoreRes
    /// </summary>
    [GameCommand(1048)]
    internal sealed class StorePacketProcessor : ClientPacketProcessor
    {
        internal StorePacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetStoreResponsePacket>(
                new GetStoreRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            var items = result?.Items ?? Array.Empty<StoreItemSummary>();
            for (var i = 0; i < items.Length; i++)
            {
                var item = new ProtoWriter();
                item.WriteVarint(1, items[i].Id);
                item.WriteVarint(2, items[i].Count);
                body.WriteMessage(1, item);
            }

            return body.ToArray();
        }
    }
}
