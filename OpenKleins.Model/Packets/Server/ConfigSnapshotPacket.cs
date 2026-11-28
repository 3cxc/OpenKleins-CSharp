using MessagePack;
using OpenKleins.Model.Configuration;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 配置表快照包, 客户端把导出的配置表交给服务端
    /// </summary>
    [MessagePackObject]
    public sealed class ConfigSnapshotPacket : Packet
    {
        public override string TypeId { get; set; } = "config_snapshot";

        [Key(2)]
        public ConfigSnapshot Snapshot { get; set; } = new ConfigSnapshot();
    }
}


