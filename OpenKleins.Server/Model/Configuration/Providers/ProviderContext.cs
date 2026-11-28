using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 各数据提供器共享的存档和资源上下文
    /// </summary>
    internal sealed class ProviderContext
    {
        public ProviderContext(SaveService saves, GameResourceLoaderService resources, StatusService status)
        {
            Saves = saves;
            Resources = resources;
            Status = status;
        }

        public SaveService Saves { get; }

        public GameResourceLoaderService Resources { get; }

        public StatusService Status { get; }

        public SaveFile Save
        {
            get { return Saves.Current; }
        }

        public void SaveGame()
        {
            Saves.QueueSave();
            Status.MarkSaved();
        }

        public void Reset()
        {
            Saves.Reset();
            Status.MarkSaved();
        }
    }
}

