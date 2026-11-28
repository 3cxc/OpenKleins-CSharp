namespace OpenKleins.Server.Model.DataStructures.Room
{
    /// <summary>
    /// 宿舍房间分配存档
    /// </summary>
    public sealed class RoomState
    {
        public int FloorIndex { get; set; }
        public int RoomIndex { get; set; }
        public uint RoleId { get; set; }
        public uint MoveInTime { get; set; }
    }
}
