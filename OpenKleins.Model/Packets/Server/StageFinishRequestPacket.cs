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
        [Key(0)]
        public int Result { get; set; }

        [Key(1)]
        public int Type { get; set; }

        [Key(2)]
        public int Chapter { get; set; }

        [Key(3)]
        public int Main { get; set; }

        [Key(4)]
        public int Minor { get; set; }
    }
}
