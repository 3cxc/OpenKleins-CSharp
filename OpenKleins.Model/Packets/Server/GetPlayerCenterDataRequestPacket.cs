using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 查询玩家中心数据
    /// </summary>
    [MessagePackObject]
    public sealed class GetPlayerCenterDataRequestPacket : Packet
    {
    }
}
