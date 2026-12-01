using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取玩家背包
    /// </summary>
    [MessagePackObject]
    public sealed class GetStoreRequestPacket : Packet
    {
    }
}
