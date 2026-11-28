using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理玩家中心数据查询
    /// </summary>
    [GameCommand(1156)]
    internal sealed class GetPlayerCenterDataPacketProcessor : ClientPacketProcessor
    {
        internal GetPlayerCenterDataPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetPlayerCenterDataResponsePacket>(
                new GetPlayerCenterDataRequestPacket(),
                token).ConfigureAwait(false);

            var center = result.PlayerCenter ?? new PlayerCenterData();
            var data = new ProtoWriter();
            var account = new ProtoWriter();
            account.WriteVarint(1, center.AccId);
            data.WriteMessage(1, account);
            data.WriteString(2, center.Name ?? string.Empty);
            data.WriteVarint(3, center.HeadId);
            data.WriteString(4, center.SignStr ?? string.Empty);
            data.WriteVarint(5, center.CreateTm);
            data.WriteVarint(6, center.RoleNum);
            data.WriteVarint(7, center.HeadFrameId);
            data.WriteVarint(8, center.AchievementNum);
            if (center.Honors != null)
            {
                for (var i = 0; i < center.Honors.Length; i++)
                {
                    var honor = new ProtoWriter();
                    honor.WriteVarint(1, center.Honors[i]);
                    data.WriteMessage(9, honor);
                }
            }

            var body = new ProtoWriter();
            body.WriteMessage(1, data);
            return body.ToArray();
        }
    }
}
