using Microsoft.Extensions.Hosting;
using OpenKleins.Model.Packets.Abstract;
using OpenKleins.Model.Packets.Processor;
using OpenKleins.Server.Model.Configuration.Providers;
using OpenKleins.Server.Model.Logging;
using OpenKleins.Server.Model.Packets;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// 数据包处理器注册与分发服务
    /// </summary>
    internal sealed class PacketRegistryService : IHostedService
    {
        private readonly PacketHandler _handler = new PacketHandler();
        private readonly PacketDataProvider _data;
        private readonly GameResourceLoaderService _resources;
        private readonly Func<LiteNetLibServerService> _networkFactory;

        public PacketRegistryService(
            SaveService saves,
            GameResourceLoaderService resources,
            StatusService status,
            Func<LiteNetLibServerService> networkFactory)
        {
            _resources = resources;
            _networkFactory = networkFactory;
            _data = new PacketDataProvider(saves, resources, status);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var network = _networkFactory();
            _handler.Register<HelloRequestPacket>(HelloRequestPacketProcessor.CreateHandler(new HelloRequestPacketProcessor(network, _resources)));
            _handler.Register<LoginRequestPacket>(LoginRequestPacketProcessor.CreateHandler(new LoginRequestPacketProcessor(network, _data)));
            _handler.Register<GetRolesRequestPacket>(GetRolesRequestPacketProcessor.CreateHandler(new GetRolesRequestPacketProcessor(network, _data)));
            _handler.Register<GetTeamsRequestPacket>(GetTeamsRequestPacketProcessor.CreateHandler(new GetTeamsRequestPacketProcessor(network, _data)));
            _handler.Register<GetStagesRequestPacket>(GetStagesRequestPacketProcessor.CreateHandler(new GetStagesRequestPacketProcessor(network, _data)));
            _handler.Register<GetStoreRequestPacket>(GetStoreRequestPacketProcessor.CreateHandler(new GetStoreRequestPacketProcessor(network, _data)));
            _handler.Register<GetModuleUnlockRequestPacket>(GetModuleUnlockRequestPacketProcessor.CreateHandler(new GetModuleUnlockRequestPacketProcessor(network, _data)));
            _handler.Register<RoleLevelUpRequestPacket>(RoleLevelUpRequestPacketProcessor.CreateHandler(new RoleLevelUpRequestPacketProcessor(network, _data)));
            _handler.Register<ModifyTeamRequestPacket>(ModifyTeamRequestPacketProcessor.CreateHandler(new ModifyTeamRequestPacketProcessor(network, _data)));
            _handler.Register<ShortcutTeamRequestPacket>(ShortcutTeamRequestPacketProcessor.CreateHandler(new ShortcutTeamRequestPacketProcessor(network, _data)));
            _handler.Register<RenameTeamRequestPacket>(RenameTeamRequestPacketProcessor.CreateHandler(new RenameTeamRequestPacketProcessor(network, _data)));
            _handler.Register<GetRoomsRequestPacket>(GetRoomsRequestPacketProcessor.CreateHandler(new GetRoomsRequestPacketProcessor(network, _data)));
            _handler.Register<AssignRoomRequestPacket>(AssignRoomRequestPacketProcessor.CreateHandler(new AssignRoomRequestPacketProcessor(network, _data)));
            _handler.Register<GetCockpitRequestPacket>(GetCockpitRequestPacketProcessor.CreateHandler(new GetCockpitRequestPacketProcessor(network, _data)));
            _handler.Register<SetCockpitRequestPacket>(SetCockpitRequestPacketProcessor.CreateHandler(new SetCockpitRequestPacketProcessor(network, _data)));
            _handler.Register<AskRoomRequestPacket>(AskRoomRequestPacketProcessor.CreateHandler(new AskRoomRequestPacketProcessor(network, _data)));
            _handler.Register<GetPlayerCenterDataRequestPacket>(GetPlayerCenterDataRequestPacketProcessor.CreateHandler(new GetPlayerCenterDataRequestPacketProcessor(network, _data)));
            _handler.Register<GetSettingsRequestPacket>(GetSettingsRequestPacketProcessor.CreateHandler(new GetSettingsRequestPacketProcessor(network, _data)));
            _handler.Register<SetSettingRequestPacket>(SetSettingRequestPacketProcessor.CreateHandler(new SetSettingRequestPacketProcessor(network, _data)));
            _handler.Register<GetTaskTypesRequestPacket>(GetTaskTypesRequestPacketProcessor.CreateHandler(new GetTaskTypesRequestPacketProcessor(network, _data)));
            _handler.Register<GetTaskListRequestPacket>(GetTaskListRequestPacketProcessor.CreateHandler(new GetTaskListRequestPacketProcessor(network, _data)));
            _handler.Register<SignInfoRequestPacket>(SignInfoRequestPacketProcessor.CreateHandler(new SignInfoRequestPacketProcessor(network, _data)));
            _handler.Register<SignRequestPacket>(SignRequestPacketProcessor.CreateHandler(new SignRequestPacketProcessor(network, _data)));
            _handler.Register<GetActivityTimesRequestPacket>(GetActivityTimesRequestPacketProcessor.CreateHandler(new GetActivityTimesRequestPacketProcessor(network, _data)));
            _handler.Register<GetLimitActivityTimesRequestPacket>(GetLimitActivityTimesRequestPacketProcessor.CreateHandler(new GetLimitActivityTimesRequestPacketProcessor(network, _data)));
            _handler.Register<HeroBuyRequestPacket>(HeroBuyRequestPacketProcessor.CreateHandler(new HeroBuyRequestPacketProcessor(network, _data)));
            _handler.Register<GetMailsRequestPacket>(GetMailsRequestPacketProcessor.CreateHandler(new GetMailsRequestPacketProcessor(network, _data)));
            _handler.Register<GetPublicRecruitInfoRequestPacket>(GetPublicRecruitInfoRequestPacketProcessor.CreateHandler(new GetPublicRecruitInfoRequestPacketProcessor(network, _data)));
            _handler.Register<StageStartRequestPacket>(StageStartRequestPacketProcessor.CreateHandler(new StageStartRequestPacketProcessor(network, _data)));
            _handler.Register<StageFinishRequestPacket>(StageFinishRequestPacketProcessor.CreateHandler(new StageFinishRequestPacketProcessor(network, _data)));
            _handler.Register<RecruitInfoRequestPacket>(RecruitInfoRequestPacketProcessor.CreateHandler(new RecruitInfoRequestPacketProcessor(network, _data)));
            _handler.Register<RecruitDrawRequestPacket>(RecruitDrawRequestPacketProcessor.CreateHandler(new RecruitDrawRequestPacketProcessor(network)));
            _handler.Register<ShopListRequestPacket>(ShopListRequestPacketProcessor.CreateHandler(new ShopListRequestPacketProcessor(network)));
            _handler.Register<ShopBuyRequestPacket>(ShopBuyRequestPacketProcessor.CreateHandler(new ShopBuyRequestPacketProcessor(network)));
            _handler.Register<SkinInfoRequestPacket>(SkinInfoRequestPacketProcessor.CreateHandler(new SkinInfoRequestPacketProcessor(network, _data)));
            _handler.Register<SetSkinRequestPacket>(SetSkinRequestPacketProcessor.CreateHandler(new SetSkinRequestPacketProcessor(network, _data)));
            _handler.Register<AdminRequestPacket>(AdminRequestPacketProcessor.CreateHandler(new AdminRequestPacketProcessor(network, _data)));
            _handler.Register<ConfigSnapshotPacket>(ConfigSnapshotPacketProcessor.CreateHandler(new ConfigSnapshotPacketProcessor(network, _resources, _data)));
            _handler.Register<PingRequestPacket>(PingRequestPacketProcessor.CreateHandler(new PingRequestPacketProcessor(network)));

            if (!_resources.IsEmpty)
            {
                _data.UnlockAllRoles();
                _data.UnlockAllItems();
                _data.UnlockAllStages();
            }

            Log.Print($"Registered {_handler.GetPacketHandlers().ToString(System.Globalization.CultureInfo.InvariantCulture)} packet processor(s).");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public void HandlePacket(Packet packet, int peerId) => _handler.HandlePacket(packet, peerId);
    }
}

