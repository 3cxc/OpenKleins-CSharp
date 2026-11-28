using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 编队列表, 每个编队带成员和人数上限
    /// </summary>
    [MessagePackObject]
    public sealed class GetTeamsResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_teams_response";

        [Key(2)]
        public TeamSummary[] Teams { get; set; } = System.Array.Empty<TeamSummary>();
    }
}








