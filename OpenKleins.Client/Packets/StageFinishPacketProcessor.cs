using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 保存进度并返回 CSStageFinishRes
    /// </summary>
    [GameCommand(1076)]
    internal sealed class StageFinishPacketProcessor : ClientPacketProcessor
    {
        internal StageFinishPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var type = 0;
            var chapter = 0;
            var main = 0;
            var minor = 0;
            var remainHp = 0u;

            foreach (var field in fields)
            {
                if (field.Field == 2)
                {
                    var stage = ProtoReader.ReadFields(field.Bytes);
                    type = (int)ProtoReader.GetVarint(stage, 1, 0);
                    chapter = (int)ProtoReader.GetVarint(stage, 2, 0);
                    main = (int)ProtoReader.GetVarint(stage, 3, 0);
                    minor = (int)ProtoReader.GetVarint(stage, 4, 0);
                }
                else if (field.Field == 3)
                {
                    var battle = ProtoReader.ReadFields(field.Bytes);
                    remainHp = (uint)ProtoReader.GetVarint(battle, 1, 0);
                }
            }

            var result = await Session.RequestAsync<StageFinishResponsePacket>(
                new StageFinishRequestPacket
                {
                    Result = remainHp > 0 ? 1 : 0,
                    Type = type,
                    Chapter = chapter,
                    Main = main,
                    Minor = minor
                },
                token).ConfigureAwait(false);

            var stageData = new ProtoWriter();
            stageData.WriteVarint(1, (ulong)type);
            stageData.WriteVarint(2, (ulong)chapter);
            stageData.WriteVarint(3, (ulong)main);
            stageData.WriteVarint(4, (ulong)minor);

            var finishData = new ProtoWriter();
            finishData.WriteVarint(1, (ulong)result.Score);
            finishData.WriteVarint(6, 1);

            var body = new ProtoWriter();
            body.WriteMessage(1, finishData);
            body.WriteMessage(2, stageData);
            return body.ToArray();
        }
    }
}
