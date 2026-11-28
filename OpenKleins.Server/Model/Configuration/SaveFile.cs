using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.DataStructures;
using OpenKleins.Server.Model.DataStructures.Mail;
using OpenKleins.Server.Model.DataStructures.Room;

namespace OpenKleins.Server.Model.Configuration
{
    /// <summary>
    /// 服务端存档
    /// </summary>
    public sealed class SaveFile
    {
        public int Version { get; set; } = 1;

        public PlayerState Player { get; set; } = new PlayerState();

        public RoleState[] Roles { get; set; } = Array.Empty<RoleState>();

        public InventoryItem[] Items { get; set; } = Array.Empty<InventoryItem>();

        public TeamState[] Teams { get; set; } = Array.Empty<TeamState>();

        public RoomState[] Rooms { get; set; } = Array.Empty<RoomState>();

        public CockpitAssignment[] Cockpit { get; set; } = Array.Empty<CockpitAssignment>();

        public SettingEntry[] Settings { get; set; } = Array.Empty<SettingEntry>();

        public SignState Sign { get; set; } = new SignState();

        public MailboxState Mailbox { get; set; } = new MailboxState();

        public int ActiveActivityTimeId { get; set; }

        public StageProgress[] Stages { get; set; } = Array.Empty<StageProgress>();

        public SkinState[] Skins { get; set; } = Array.Empty<SkinState>();

        public RecruitState Recruit { get; set; } = new RecruitState();

        public long SavedAt { get; set; }
    }
}
