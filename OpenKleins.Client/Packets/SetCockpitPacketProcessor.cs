using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理工位保存请求
    /// </summary>
    [GameCommand(1215)]
    internal sealed class SetCockpitPacketProcessor : ClientPacketProcessor
    {
        internal SetCockpitPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var assignments = new List<CockpitAssignment>();
            foreach (var field in fields)
            {
                if (field.Field != 1)
                {
                    continue;
                }

                var item = ProtoReader.ReadFields(field.Bytes);
                assignments.Add(new CockpitAssignment
                {
                    Position = (uint)ProtoReader.GetVarint(item, 1, 0),
                    RoleId = (uint)ProtoReader.GetVarint(item, 2, 0)
                });
            }

            await Session.RequestAsync<SetCockpitResponsePacket>(
                new SetCockpitRequestPacket { Assignments = assignments.ToArray() },
                token).ConfigureAwait(false);
            return Array.Empty<byte>();
        }
    }
}
