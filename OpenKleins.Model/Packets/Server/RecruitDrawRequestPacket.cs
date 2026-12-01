using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 抽卡请求, 带抽取次数和卡池号
    /// </summary>
    [MessagePackObject]
    public sealed class RecruitDrawRequestPacket : Packet
    {
        [Key(0)]
        public int Times { get; set; }

        [Key(1)]
        public int PoolId { get; set; }
    }
}
