using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 存档数据到网络数据的转换入口
    /// </summary>
    internal sealed class PacketDataProvider
    {
        private readonly ProviderContext context;

        public PacketDataProvider(SaveService saves, GameResourceLoaderService resources, StatusService status)
        {
            context = new ProviderContext(saves, resources, status);
            Players = new PlayerProvider(context);
            Roles = new RoleProvider(context);
            Teams = new TeamProvider(context, Roles);
            Stages = new StageProvider(context);
            Inventory = new InventoryProvider(context);
            Recruits = new RecruitProvider(context);
            Tasks = new TaskProvider(context);
            Activities = new ActivityProvider(context);
            Signs = new SignProvider(context);
            Settings = new SettingsProvider(context);
            Rooms = new RoomProvider(context);
            Cockpit = new CockpitProvider(context);
            Mails = new MailProvider(context);
            Modules = new ModuleProvider(context);
        }

        public PlayerProvider Players { get; }

        public RoleProvider Roles { get; }

        public TeamProvider Teams { get; }

        public StageProvider Stages { get; }

        public InventoryProvider Inventory { get; }

        public RecruitProvider Recruits { get; }

        public TaskProvider Tasks { get; }

        public ActivityProvider Activities { get; }

        public SignProvider Signs { get; }

        public SettingsProvider Settings { get; }

        public RoomProvider Rooms { get; }

        public CockpitProvider Cockpit { get; }

        public MailProvider Mails { get; }

        public ModuleProvider Modules { get; }

        public void EnsurePlayer() => Players.EnsurePlayer();

        public PlayerProfile BuildPlayer() => Players.BuildPlayer();

        public GetPlayerCenterDataResponsePacket BuildPlayerCenter() => Players.BuildPlayerCenter();

        public RoleSummary[] BuildRoles() => Roles.BuildRoles();

        public RoleSummary[] BuildTeamRoles(int groupIndex) => Teams.BuildTeamRoles(groupIndex);

        public TeamSummary[] BuildTeams() => Teams.BuildTeams();

        public GetMailsResponsePacket BuildMails() => Mails.BuildMails();

        public GetActivityTimesResponsePacket BuildActivityTimes() => Activities.BuildActivityTimes();

        public GetLimitActivityTimesResponsePacket BuildLimitActivityTimes() => Activities.BuildLimitActivityTimes();

        public GetPublicRecruitInfoResponsePacket BuildPublicRecruitInfo() => Recruits.BuildPublicRecruitInfo();

        public GetTaskTypesResponsePacket BuildTaskTypes() => Tasks.BuildTaskTypes();

        public GetTaskListResponsePacket BuildTaskList(uint taskType, uint param) => Tasks.BuildTaskList(taskType, param);

        public SignInfoResponsePacket BuildSignInfo() => Signs.BuildSignInfo();

        public SignResponsePacket SignToday() => Signs.SignToday();

        public GetSettingsResponsePacket GetSettings() => Settings.GetSettings();

        public SetSettingResponsePacket SetSetting(SetSettingRequestPacket request) => Settings.SetSetting(request);

        public AskRoomResponsePacket AskRoom(AskRoomRequestPacket request) => Rooms.AskRoom(request);

        public GetCockpitResponsePacket BuildCockpit() => Cockpit.BuildCockpit();

        public SetCockpitResponsePacket SetCockpit(SetCockpitRequestPacket request) => Cockpit.SetCockpit(request);

        public GetRoomsResponsePacket BuildRooms() => Rooms.BuildRooms();

        public AssignRoomResponsePacket AssignRoom(AssignRoomRequestPacket request) => Rooms.AssignRoom(request);

        public TeamOperationResponsePacket ModifyTeam(ModifyTeamRequestPacket request) => Teams.ModifyTeam(request);

        public TeamOperationResponsePacket ShortcutTeam(ShortcutTeamRequestPacket request) => Teams.ShortcutTeam(request);

        public TeamOperationResponsePacket RenameTeam(RenameTeamRequestPacket request) => Teams.RenameTeam(request);

        public GetStagesResponsePacket BuildStages() => Stages.BuildStages();

        public GetStoreResponsePacket BuildStore() => Inventory.BuildStore();

        public GetModuleUnlockResponsePacket BuildModuleUnlocks() => Modules.BuildModuleUnlocks();

        public SkinEntry[] BuildSkins() => Roles.BuildSkins();

        public HeroBuyResponsePacket DrawRecruit(uint poolId, uint times) => Recruits.DrawRecruit(poolId, times);

        public RecruitPoolSummary[] BuildRecruitPools() => Recruits.BuildRecruitPools();

        public bool SetSkin(uint roleId, uint skinId) => Roles.SetSkin(roleId, skinId);

        public void FinishStage(int type, int chapter, int main, int minor, int score) =>
            Stages.FinishStage(type, chapter, main, minor, score);

        public bool UnlockAllRoles() => Roles.UnlockAllRoles();

        public bool UnlockAllItems() => Inventory.UnlockAllItems();

        public RoleLevelUpResponsePacket LevelUpRole(uint roleId, int materialCount) =>
            Roles.LevelUpRole(roleId, materialCount);

        public bool GrantItem(uint itemId, int count) => Inventory.GrantItem(itemId, count);

        public bool UnlockAllStages() => Stages.UnlockAllStages();

        public void SaveGame() => context.SaveGame();

        public void Reset() => context.Reset();

        public void SetLevel(uint level) => Players.SetLevel(level);
    }
}

