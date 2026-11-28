using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取皮肤信息的请求
    /// </summary>
    [MessagePackObject]
    public sealed class SkinInfoRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "skin_info_request";

    }
}








