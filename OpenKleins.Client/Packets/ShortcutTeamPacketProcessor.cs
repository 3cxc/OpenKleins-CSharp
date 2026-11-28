using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理编队快速编组请求，保存后返回空响应
    /// </summary>
    [GameCommand(1078)]
    internal sealed class ShortcutTeamPacketProcessor : ClientPacketProcessor
    {
        internal ShortcutTeamPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var members = new List<TeamMember>();
            foreach (var field in fields)
            {
                if (field.Field != 3)
                {
                    continue;
                }

                var roleFields = ProtoReader.ReadFields(field.Bytes);
                members.Add(new TeamMember
                {
                    RoleId = (uint)ProtoReader.GetVarint(roleFields, 1, 0),
                    TalentId = (uint)ProtoReader.GetVarint(roleFields, 2, 0)
                });
            }

            var request = new ShortcutTeamRequestPacket
            {
                GroupIndex = (int)ProtoReader.GetVarint(fields, 1, 0),
                Members = members.ToArray()
            };

            await Session.RequestAsync<TeamOperationResponsePacket>(request, token).ConfigureAwait(false);
            return Array.Empty<byte>();
        }
    }
}
