using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 关卡结算请求, 带胜负和关卡坐标
    /// </summary>
    [MessagePackObject]
    public sealed class StageFinishRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "stage_finish_request";

        [Key(2)]
        public int Result { get; set; }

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








