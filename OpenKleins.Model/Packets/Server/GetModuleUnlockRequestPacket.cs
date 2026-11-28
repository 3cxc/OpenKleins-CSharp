using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取已解锁功能模块
    /// </summary>
    [MessagePackObject]
    public sealed class GetModuleUnlockRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_module_unlock_request";
    }
}

