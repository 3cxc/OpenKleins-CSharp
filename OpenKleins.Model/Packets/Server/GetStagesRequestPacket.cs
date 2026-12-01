using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取关卡列表的请求
    /// </summary>
    [MessagePackObject]
    public sealed class GetStagesRequestPacket : Packet
    {

    }
}
