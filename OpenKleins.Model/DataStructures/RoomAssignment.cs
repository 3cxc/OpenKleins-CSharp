using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 宿舍房间分配
    /// </summary>
    [MessagePackObject]
    public sealed class RoomAssignment
    {
        [Key(0)]
        public int FloorIndex { get; set; }

        [Key(1)]
        public int RoomIndex { get; set; }

        [Key(2)]
        public uint RoleId { get; set; }

        [Key(3)]
        public uint MoveInTime { get; set; }
    }
}
