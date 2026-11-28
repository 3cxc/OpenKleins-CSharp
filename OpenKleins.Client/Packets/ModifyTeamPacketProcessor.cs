using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理编队成员修改请求
    /// </summary>
    [GameCommand(1060)]
    internal sealed class ModifyTeamPacketProcessor : ClientPacketProcessor
    {
        internal ModifyTeamPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var request = new ModifyTeamRequestPacket
            {
                GroupIndex = (int)ProtoReader.GetVarint(fields, 1, 0),
                SlotIndex = (int)ProtoReader.GetVarint(fields, 2, 0),
                ModifyType = (int)ProtoReader.GetVarint(fields, 3, 0),
                HeroId = (uint)ProtoReader.GetVarint(fields, 4, 0),
                TalentId = (uint)ProtoReader.GetVarint(fields, 5, 0)
            };

            await Session.RequestAsync<TeamOperationResponsePacket>(request, token).ConfigureAwait(false);
            return Array.Empty<byte>();
        }
    }
}
