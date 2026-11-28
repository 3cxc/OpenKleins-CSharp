using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 结算结果
    /// </summary>
    [MessagePackObject]
    public sealed class StageFinishResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "stage_finish_response";

        [Key(2)]
        public int Score { get; set; }

        [Key(3)]
        public RoleSummary[] Roles { get; set; } = System.Array.Empty<RoleSummary>();
    }
}








