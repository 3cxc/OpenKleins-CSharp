using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 玩家中心数据响应
    /// </summary>
    [MessagePackObject]
    public sealed class GetPlayerCenterDataResponsePacket : Packet
    {
        [Key(0)]
        public PlayerCenterData PlayerCenter { get; set; } = new PlayerCenterData();
    }
}
