using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理宿舍分配请求
    /// </summary>
    [GameCommand(1172)]
    internal sealed class AssignRoomPacketProcessor : ClientPacketProcessor
    {
        internal AssignRoomPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var request = new AssignRoomRequestPacket
            {
                RoleId = (uint)ProtoReader.GetVarint(fields, 1, 0),
                FloorIndex = (int)ProtoReader.GetVarint(fields, 2, 0),
                RoomIndex = (int)ProtoReader.GetVarint(fields, 3, 0)
            };

            await Session.RequestAsync<AssignRoomResponsePacket>(request, token).ConfigureAwait(false);
            return Array.Empty<byte>();
        }
    }
}
