using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets
{
    /// <summary>
    /// 处理配置表快照
    /// </summary>
    internal sealed class ConfigSnapshotPacketProcessor : PacketProcessor<ConfigSnapshotPacket>
    {
        private readonly GameResourceLoaderService resources;
        private readonly PacketDataProvider data;

        public ConfigSnapshotPacketProcessor(LiteNetLibServerService network, GameResourceLoaderService resources, PacketDataProvider data)
            : base(network)
        {
            this.resources = resources;
            this.data = data;
        }

        protected override void Handle(ConfigSnapshotPacket packet, int peerId)
        {
            resources.Import(packet.Snapshot);
            data.UnlockAllRoles();
            data.UnlockAllItems();
            data.UnlockAllStages();
            Send(peerId, new AdminResponsePacket { Success = true, Message = "配置表已导入并解锁" });
        }
    }
}

