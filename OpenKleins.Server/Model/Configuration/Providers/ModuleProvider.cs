namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 功能模块解锁数据
    /// </summary>
    internal sealed class ModuleProvider
    {
        private readonly ProviderContext context;

        public ModuleProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetModuleUnlockResponsePacket BuildModuleUnlocks()
        {
            if (Environment.GetEnvironmentVariable("OPENKLEINS_SAFE_MODE") == "1")
            {
                return new GetModuleUnlockResponsePacket();
            }

            var ids = new HashSet<uint>();
            AddModuleIds(ids, "dataconfig_system_unlock", "module_id");
            AddModuleIds(ids, "dataconfig_module_unlock_config", "module_id");
            AddModuleIds(ids, "dataconfig_module_unlock_config", "id");

            // 本地服务端开放所有普通模块
            // 1039 是首充模块，保持禁用
            for (var id = 1001u; id <= 1050u; id++)
            {
                if (id != 1039u)
                {
                    ids.Add(id);
                }
            }

            ids.Remove(1039u);

            var modules = new List<uint>(ids);
            modules.Sort();
            return new GetModuleUnlockResponsePacket { ModuleIds = modules.ToArray() };
        }

        private void AddModuleIds(HashSet<uint> ids, string tableName, string fieldName)
        {
            var rows = context.Resources.GetRows(tableName);
            for (var i = 0; i < rows.Length; i++)
            {
                var id = rows[i].GetLong(fieldName, -1);
                if (id > 0 && id <= uint.MaxValue)
                {
                    ids.Add((uint)id);
                }
            }
        }
    }
}

