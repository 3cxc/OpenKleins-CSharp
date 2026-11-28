using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理功能模块请求，拉取已解锁模块并生成 CSGetUnlockModuleRes
    /// </summary>
    [GameCommand(1203)]
    internal sealed class ModuleUnlockPacketProcessor : ClientPacketProcessor
    {
        internal ModuleUnlockPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetModuleUnlockResponsePacket>(
                new GetModuleUnlockRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            var ids = result?.ModuleIds ?? Array.Empty<uint>();
            for (var i = 0; i < ids.Length; i++)
            {
                var module = new ProtoWriter();
                module.WriteVarint(1, ids[i]);
                body.WriteMessage(1, module);
            }

            return body.ToArray();
        }
    }
}
