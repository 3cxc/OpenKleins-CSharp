namespace OpenKleins.Patcher.Modules
{
    /// <summary>
    /// Lua 补丁加载器
    /// </summary>
    internal sealed class LuaPatchLoader
    {
        private readonly IPatcherLog log;
        private readonly string luaRoot;

        public LuaPatchLoader(IPatcherLog log)
        {
            this.log = log;
            var pluginDirectory = Path.GetDirectoryName(typeof(LuaPatchLoader).Assembly.Location)!;
            luaRoot = Path.Combine(pluginDirectory, "lua");
        }

        /// <summary>
        /// 按文件名顺序执行所有运行时补丁
        /// </summary>
        public bool ApplyRuntimePatches()
        {
            var directory = Path.Combine(luaRoot, "patches");
            if (!Directory.Exists(directory))
            {
                log.Warn($"[Lua] patch-dir missing: {LogFields.Quote(directory)}.");
                return false;
            }

            var files = Directory.GetFiles(directory, "*.lua", SearchOption.AllDirectories);
            Array.Sort(files, StringComparer.Ordinal);
            if (files.Length == 0)
            {
                log.Warn($"[Lua] no patches: {LogFields.Quote(directory)}.");
                return false;
            }

            var allApplied = true;
            var appliedCount = 0;
            for (var i = 0; i < files.Length; i++)
            {
                var path = files[i];
                var name = Path.GetFileName(path);
                var result = ExecuteFile(path, "OpenKleinsPatch:" + name);
                if (result == "applied" || result == "already applied")
                {
                    appliedCount++;
                }
                else
                {
                    allApplied = false;
                }

                log.Debug($"[Lua] patch name: {LogFields.Quote(name)} (result={LogFields.Quote(result)}).");
            }

            log.Info($"[Lua] patches total: {files.Length}, applied: {appliedCount}, failed: {files.Length - appliedCount}.");
            return allApplied;
        }

        /// <summary>
        /// 执行配置导出脚本并返回 Lua 返回的 JSON 字符串
        /// </summary>
        public string? RunConfigExport()
        {
            var path = Path.Combine(luaRoot, "config", "export.lua");
            if (!File.Exists(path))
            {
                log.Warn($"[Lua] config-export script missing: {LogFields.Quote(path)}.");
                return null;
            }

            return ExecuteFile(path, "OpenKleinsConfigExport");
        }

        private string? ExecuteFile(string path, string chunkName)
        {
            try
            {
                var state = LuaClient.GetMainState();
                if (state == null)
                {
                    return null;
                }

                return state.DoString<string>(File.ReadAllText(path), chunkName);
            }
            catch (Exception ex)
            {
                log.Error($"[Lua] patch failed name: {LogFields.Quote(Path.GetFileName(path))} {LogFields.Err(ex)}.", ex);
                return null;
            }
        }
    }
}
