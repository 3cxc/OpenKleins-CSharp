using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 开战结果, 返回服务器时间和参战角色
    /// </summary>
    [MessagePackObject]
    public sealed class StageStartResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "stage_start_response";

        [Key(2)]
        public long ServerTime { get; set; }

        [Key(3)]
        public RoleSummary[] Roles { get; set; } = System.Array.Empty<RoleSummary>();

        [Key(4)]
        public long BattleId { get; set; }
    }
}








