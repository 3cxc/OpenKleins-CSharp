namespace OpenKleins.Patcher.Modules
{
    internal sealed class ConfigExporter
    {
        private const int MaxAttempts = 3;

        private readonly GameBridge bridge;
        private readonly LuaPatchLoader lua;
        private readonly Action<string> log;
        private DateTime nextAttempt;
        private int attempts;
        private volatile bool running;
        private volatile bool done;
        private volatile bool enabled;

        public ConfigExporter(GameBridge bridge, LuaPatchLoader lua, Action<string> log)
        {
            this.bridge = bridge;
            this.lua = lua;
            this.log = log;
        }

        public void Start()
        {
            if (done)
            {
                return;
            }

            enabled = true;
            attempts = 0;
            nextAttempt = DateTime.UtcNow.AddSeconds(5);
        }

        /// <summary>
        /// 在业务登录包发出前导出配置
        /// </summary>
        public bool ExportBeforeLogin()
        {
            if (done)
            {
                return true;
            }

            if (running || !bridge.IsReady || LuaClient.GetMainState() == null)
            {
                return false;
            }

            running = true;
            ExportOnMainThread();
            return done;
        }

        public void Tick()
        {
            if (enabled && !done && attempts >= MaxAttempts)
            {
                done = true;
                log("config export gave up after " + MaxAttempts + " attempt(s)");
                return;
            }

            if (!enabled || done || running || DateTime.UtcNow < nextAttempt)
            {
                return;
            }

            if (!bridge.IsReady || LuaClient.GetMainState() == null)
            {
                nextAttempt = DateTime.UtcNow.AddSeconds(1);
                return;
            }

            running = true;
            nextAttempt = DateTime.UtcNow.AddSeconds(10);
            if (!MainThreadDispatcher.Post(() =>
                {
                    try
                    {
                        ExportOnMainThread();
                    }
                    finally
                    {
                        running = false;
                    }
                }))
            {
                running = false;
            }
        }

        private void ExportOnMainThread()
        {
            attempts++;
            try
            {
                if (LuaClient.GetMainState() == null)
                {
                    return;
                }

                var result = lua.RunConfigExport();
                if (string.IsNullOrEmpty(result) || result[0] != '{')
                {
                    log("config export lua result: " + (result ?? "<null>"));
                    return;
                }

                var snapshot = ConfigSnapshotReader.ReadJson(result);
                if (snapshot.Tables.Length == 0)
                {
                    log("config export contains no tables");
                    return;
                }

                if (!bridge.SendConfigSnapshot(snapshot))
                {
                    log("config export waiting for server link");
                    return;
                }

                done = true;
                log("config export sent: " + snapshot.Tables.Length + " table(s), " + result.Length + " chars");
            }
            catch (Exception ex)
            {
                log("config export failed: " + ex.Message);
            }
            finally
            {
                running = false;
            }
        }
    }
}
