using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.DataStructures.Room;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 宿舍房间和入住数据
    /// </summary>
    internal sealed class RoomProvider
    {
        private readonly ProviderContext context;

        public RoomProvider(ProviderContext context)
        {
            this.context = context;
        }

        public AskRoomResponsePacket AskRoom(AskRoomRequestPacket request)
        {
            for (var i = 0; i < context.Save.Rooms.Length; i++)
            {
                if (context.Save.Rooms[i].FloorIndex == request.FloorIndex &&
                    context.Save.Rooms[i].RoomIndex == request.RoomIndex)
                {
                    return new AskRoomResponsePacket
                    {
                        HostRoleId = context.Save.Rooms[i].RoleId,
                        MoveInTime = context.Save.Rooms[i].MoveInTime
                    };
                }
            }

            return new AskRoomResponsePacket();
        }

        public GetRoomsResponsePacket BuildRooms()
        {
            var rooms = new List<RoomAssignment>(context.Save.Rooms.Length);
            for (var i = 0; i < context.Save.Rooms.Length; i++)
            {
                if (context.Save.Rooms[i].RoleId == 0)
                {
                    continue;
                }

                rooms.Add(new RoomAssignment
                {
                    FloorIndex = context.Save.Rooms[i].FloorIndex,
                    RoomIndex = context.Save.Rooms[i].RoomIndex,
                    RoleId = context.Save.Rooms[i].RoleId,
                    MoveInTime = context.Save.Rooms[i].MoveInTime
                });
            }

            return new GetRoomsResponsePacket
            {
                Rooms = rooms.ToArray(),
                UnlockedFloors = new[] { 1, 2, 3, 4, 5, 6 }
            };
        }

        public AssignRoomResponsePacket AssignRoom(AssignRoomRequestPacket request)
        {
            var rooms = new List<RoomState>(context.Save.Rooms);
            rooms.RemoveAll(room =>
                room.RoleId == request.RoleId ||
                (room.FloorIndex == request.FloorIndex && room.RoomIndex == request.RoomIndex));

            if (request.RoleId != 0)
            {
                rooms.Add(new RoomState
                {
                    FloorIndex = request.FloorIndex,
                    RoomIndex = request.RoomIndex,
                    RoleId = request.RoleId,
                    MoveInTime = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                });
            }

            context.Save.Rooms = rooms.ToArray();
            context.SaveGame();
            return new AssignRoomResponsePacket();
        }
    }
}

