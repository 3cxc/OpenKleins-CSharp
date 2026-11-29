using OpenKleins.Model;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 玩家基础资料和玩家中心数据
    /// </summary>
    internal sealed class PlayerProvider
    {
        private const uint PlayerCreatedAt = 1795536000u;

        private readonly ProviderContext context;

        public PlayerProvider(ProviderContext context)
        {
            this.context = context;
        }

        public void EnsurePlayer()
        {
            if (string.IsNullOrWhiteSpace(context.Save.Player.Name))
            {
                context.Save.Player.Name = ProtocolInfo.ProjectName;
            }

            context.SaveGame();
        }

        public PlayerProfile BuildPlayer()
        {
            var player = context.Save.Player;
            return new PlayerProfile
            {
                Id = player.Id,
                Name = player.Name,
                Level = player.Level,
                Exp = player.Exp,
                Energy = player.Energy,
                Diamond = player.Diamond,
                Gold = player.Gold,
                Copper = player.Copper
            };
        }

        /// <summary>
        /// 构建玩家中心展示数据
        /// </summary>
        public GetPlayerCenterDataResponsePacket BuildPlayerCenter()
        {
            var player = context.Save.Player;
            return new GetPlayerCenterDataResponsePacket
            {
                PlayerCenter = new PlayerCenterData
                {
                    AccId = player.Id,
                    Name = player.Name ?? string.Empty,
                    HeadId = 0,
                    SignStr = string.Empty,
                    CreateTm = PlayerCreatedAt,
                    RoleNum = (uint)(context.Save.Roles?.Length ?? 0),
                    HeadFrameId = 0,
                    AchievementNum = 0,
                    Honors = Array.Empty<uint>()
                }
            };
        }

        public void SetLevel(uint level)
        {
            context.Save.Player.Level = level;
            context.SaveGame();
        }
    }
}

