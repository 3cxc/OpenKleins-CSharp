using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 设置保存，包括更换场景与 BGM
    /// </summary>
    [GameCommand(1237)]
    internal sealed class SetSettingPacketProcessor : ClientPacketProcessor
    {
        internal SetSettingPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var entries = new List<SettingEntry>();
            foreach (var field in fields)
            {
                if (field.Field != 1)
                {
                    continue;
                }

                var item = ProtoReader.ReadFields(field.Bytes);
                entries.Add(new SettingEntry
                {
                    Key = (uint)ProtoReader.GetVarint(item, 1, 0),
                    IntValue = (uint)ProtoReader.GetVarint(item, 2, 0),
                    StrValue = ProtoReader.GetString(item, 3)
                });
            }

            await Session.RequestAsync<SetSettingResponsePacket>(
                new SetSettingRequestPacket { Settings = entries.ToArray() },
                token).ConfigureAwait(false);
            return Array.Empty<byte>();
        }
    }
}
