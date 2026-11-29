using Microsoft.Extensions.Hosting;
using OpenKleins.Model;
using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.Configuration;
using OpenKleins.Server.Model.Configuration.Launch;
using OpenKleins.Server.Model.DataStructures;
using OpenKleins.Server.Model.DataStructures.Mail;
using OpenKleins.Server.Model.DataStructures.Room;
using OpenKleins.Server.Model.Logging;
using OpenKleins.Server.Model.Serialization;
using System.Text.Json;
using System.Threading.Channels;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// 服务端数据持久化服务 使用后台队列串行执行保存
    /// </summary>
    internal sealed class SaveService : BackgroundService
    {
        private readonly Channel<byte[]> requests = Channel.CreateUnbounded<byte[]>();
        private readonly string savePath;

        public SaveService(ServerLaunchOptions options)
        {
            var directory = Path.Combine(options.DataDirectory, "saves", options.Channel);
            Directory.CreateDirectory(directory);
            savePath = Path.Combine(directory, "save.json");
            Current = LoadOrCreate();
            QueueSave();
        }

        public SaveFile Current { get; private set; }

        /// <summary>
        /// 将当前状态序列化为快照并排队写入 避免后台线程读取正在变化的对象
        /// </summary>
        public void QueueSave()
        {
            if (Current == null)
            {
                return;
            }

            try
            {
                Current.SavedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                var json = JsonSerializer.Serialize(Current, SaveJsonContext.Default.SaveFile);
                requests.Writer.TryWrite(System.Text.Encoding.UTF8.GetBytes(json));
            }
            catch (Exception ex)
            {
                Log.PrintErr("Failed to serialize server data: ", ex);
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var data in requests.Reader.ReadAllAsync(stoppingToken))
            {
                SaveNow(data);
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            requests.Writer.TryComplete();
            await base.StopAsync(cancellationToken);
        }

        private void SaveNow(byte[] data)
        {
            try
            {
                var tempPath = savePath + ".tmp";
                File.WriteAllBytes(tempPath, data);
                File.Move(tempPath, savePath, true);
            }
            catch (Exception ex)
            {
                Log.PrintErr("Failed to save server data: ", ex);
            }
        }

        public SaveFile Reset()
        {
            Current = CreateBaseline();
            QueueSave();
            return Current;
        }

        private SaveFile LoadOrCreate()
        {
            if (!File.Exists(savePath))
            {
                return CreateBaseline();
            }

            try
            {
                var json = File.ReadAllText(savePath);
                var save = JsonSerializer.Deserialize(json, SaveJsonContext.Default.SaveFile);
                if (save == null)
                {
                    throw new InvalidDataException("save file is null");
                }

                Normalize(save);
                return save;
            }
            catch (Exception)
            {
                var backupPath = savePath + ".broken_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                try
                {
                    File.Copy(savePath, backupPath, true);
                }
                catch (Exception)
                {
                }

                return CreateBaseline();
            }
        }

        private static void Normalize(SaveFile save)
        {
            save.Player ??= new PlayerState();
            save.Roles ??= Array.Empty<RoleState>();
            save.Items ??= Array.Empty<InventoryItem>();
            save.Teams ??= Array.Empty<TeamState>();
            save.Rooms ??= Array.Empty<RoomState>();
            save.Cockpit ??= Array.Empty<CockpitAssignment>();
            save.Settings ??= Array.Empty<SettingEntry>();
            save.Sign ??= new SignState();
            save.Sign.Days ??= Array.Empty<int>();
            save.Mailbox ??= new MailboxState();
            save.Mailbox.Mails ??= Array.Empty<MailboxMail>();
            save.Stages ??= Array.Empty<StageProgress>();
            save.Skins ??= Array.Empty<SkinState>();
            save.Recruit ??= new RecruitState();
        }

        internal static SaveFile CreateBaseline()
        {
            var player = new PlayerState
            {
                Id = 20210204,
                Name = ProtocolInfo.ProjectName,
                Level = 100,
                Exp = 0,
                Energy = 120,
                Diamond = 50000000,
                Gold = 50000000,
                Copper = 50000000
            };

            var roles = new[]
            {
                NewRole(1001),
                NewRole(1002),
                NewRole(1003),
                NewRole(1004),
                NewRole(1005)
            };

            var items = new[]
            {
                new InventoryItem { Id = 1, Count = 50000000 },
                new InventoryItem { Id = 2, Count = 50000000 },
                new InventoryItem { Id = 3, Count = 50000000 },
                new InventoryItem { Id = 75, Count = 50000000 }
            };

            var teams = new TeamState[6];
            for (var i = 0; i < teams.Length; i++)
            {
                teams[i] = new TeamState
                {
                    Index = i + 1,
                    Name = "Team " + (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    Members = Array.Empty<TeamMemberState>()
                };
            }

            teams[0].Members = new[]
            {
                new TeamMemberState { RoleId = 1001 },
                new TeamMemberState { RoleId = 1002 },
                new TeamMemberState { RoleId = 1003 },
                new TeamMemberState { RoleId = 1004 },
                new TeamMemberState { RoleId = 1005 }
            };

            return new SaveFile
            {
                Version = 1,
                Player = player,
                Roles = roles,
                Items = items,
                Teams = teams,
                Stages = Array.Empty<StageProgress>(),
                Skins = Array.Empty<SkinState>(),
                Recruit = new RecruitState()
            };
        }

        private static RoleState NewRole(uint id)
        {
            return new RoleState
            {
                Id = id,
                Level = 1,
                Exp = 0,
                Strength = 0,
                Potential = 0,
                Ability = 1,
                Skin = 0,
                TalentRanks = Array.Empty<int>(),
                TalentSteps = Array.Empty<int>()
            };
        }
    }
}
