using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 客户端设置数据
    /// </summary>
    internal sealed class SettingsProvider
    {
        private readonly ProviderContext context;

        public SettingsProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetSettingsResponsePacket GetSettings()
        {
            return new GetSettingsResponsePacket
            {
                Settings = context.Save.Settings ?? Array.Empty<SettingEntry>()
            };
        }

        public SetSettingResponsePacket SetSetting(SetSettingRequestPacket request)
        {
            var settings = new List<SettingEntry>(context.Save.Settings ?? Array.Empty<SettingEntry>());
            if (request.Settings != null)
            {
                for (var i = 0; i < request.Settings.Length; i++)
                {
                    settings.RemoveAll(item => item.Key == request.Settings[i].Key);
                    settings.Add(request.Settings[i]);
                }
            }

            context.Save.Settings = settings.ToArray();
            context.SaveGame();
            return new SetSettingResponsePacket();
        }
    }
}

