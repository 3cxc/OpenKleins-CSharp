namespace OpenKleins.Patcher.Modules
{
    /// <summary>
    /// Lua 补丁加载器
    /// </summary>
    internal sealed class LuaPatchLoader
    {
        private readonly Action<string> log;
        private readonly string luaRoot;

        public LuaPatchLoader(Action<string> log)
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
                log("lua patch directory missing: " + directory);
                return false;
            }

            var files = Directory.GetFiles(directory, "*.lua", SearchOption.AllDirectories);
            Array.Sort(files, StringComparer.Ordinal);
            if (files.Length == 0)
            {
                log("no lua runtime patches found");
                return false;
            }

            var allApplied = true;
            for (var i = 0; i < files.Length; i++)
            {
                var path = files[i];
                var name = Path.GetFileName(path);
                var result = ExecuteFile(path, "OpenKleinsPatch:" + name);
                if (result != "applied" && result != "already applied")
                {
                    allApplied = false;
                }

                log("lua patch [" + name + "]: " + (result ?? "<null>"));
            }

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
                log("lua config export missing: " + path);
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
                log("lua patch failed [" + Path.GetFileName(path) + "]: " + ex.Message);
                return null;
            }
        }
    }
}
