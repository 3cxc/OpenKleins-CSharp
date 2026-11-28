using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理进入宿舍请求，返回房间主人和入住时间
    /// </summary>
    [GameCommand(1176)]
    internal sealed class AskRoomPacketProcessor : ClientPacketProcessor
    {
        internal AskRoomPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var result = await Session.RequestAsync<AskRoomResponsePacket>(
                new AskRoomRequestPacket
                {
                    FloorIndex = (int)ProtoReader.GetVarint(fields, 1, 0),
                    RoomIndex = (int)ProtoReader.GetVarint(fields, 2, 0)
                },
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            body.WriteVarint(1, result.HostRoleId);
            body.WriteVarint(2, result.MoveInTime);
            return body.ToArray();
        }
    }
}
