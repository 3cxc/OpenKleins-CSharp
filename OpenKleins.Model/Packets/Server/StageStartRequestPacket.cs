using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 开始关卡的请求, 带编队下标和关卡坐标
    /// </summary>
    [MessagePackObject]
    public sealed class StageStartRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "stage_start_request";

        [Key(2)]
        public int GroupIndex { get; set; }

        [Key(3)]
        public int Type { get; set; }

        [Key(4)]
        public int Chapter { get; set; }

        [Key(5)]
        public int Main { get; set; }

        [Key(6)]
        public int Minor { get; set; }
    }
}








