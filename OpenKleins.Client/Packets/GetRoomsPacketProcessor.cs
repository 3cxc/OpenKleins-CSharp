using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理宿舍房间数据请求，生成 CSGetAllRoomDataRes
    /// </summary>
    [GameCommand(1180)]
    internal sealed class GetRoomsPacketProcessor : ClientPacketProcessor
    {
        internal GetRoomsPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var result = await Session.RequestAsync<GetRoomsResponsePacket>(
                new GetRoomsRequestPacket(),
                token).ConfigureAwait(false);

            var body = new ProtoWriter();
            var floors = result.UnlockedFloors ?? Array.Empty<int>();
            for (var floor = 0; floor < floors.Length; floor++)
            {
                var floorIndex = floors[floor];
                var floorData = new ProtoWriter();
                floorData.WriteVarint(1, (ulong)floorIndex);

                // 只发送真正有角色的房间
                for (var room = 0; room < 10; room++)
                {
                    var assignment = FindRoom(result.Rooms, floorIndex, room);
                    if (assignment == null || assignment.RoleId == 0)
                    {
                        continue;
                    }

                    var roomData = new ProtoWriter();
                    roomData.WriteVarint(1, assignment.RoleId);
                    roomData.WriteVarint(2, assignment.MoveInTime);
                    roomData.WriteVarint(3, (ulong)room);
                    floorData.WriteMessage(2, roomData);
                }

                body.WriteMessage(1, floorData);
            }

            for (var i = 0; i < floors.Length; i++)
            {
                var unlocked = new ProtoWriter();
                unlocked.WriteVarint(1, (ulong)floors[i]);
                body.WriteMessage(2, unlocked);
            }

            return body.ToArray();
        }

        private static RoomAssignment? FindRoom(
            RoomAssignment[]? rooms,
            int floor,
            int room)
        {
            if (rooms == null)
            {
                return null;
            }

            for (var i = 0; i < rooms.Length; i++)
            {
                if (rooms[i].FloorIndex == floor && rooms[i].RoomIndex == room)
                {
                    return rooms[i];
                }
            }

            return null;
        }
    }
}
