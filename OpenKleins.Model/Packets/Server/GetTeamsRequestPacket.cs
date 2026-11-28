using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取编队列表的请求
    /// </summary>
    [MessagePackObject]
    public sealed class GetTeamsRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_teams_request";

    }
}








