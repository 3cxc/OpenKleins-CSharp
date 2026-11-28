using System.Runtime.InteropServices;
using OpenKleins.Patcher.Hijack;
using OpenKleins.Patcher.Modules;

namespace OpenKleins.Patcher
{
    [BepInPlugin("openkleins.patcher", "OpenKleins.Patcher", "0.3.3")]
    public sealed class PatcherPlugin : BasePlugin
    {
        private ConfigEntry<string> host = null!;
        private ConfigEntry<int> port = null!;
        private ConfigEntry<bool> consoleUtf8 = null!;
        private LocalNetworkServer? local;
        private GameBridge? bridge;
        private ConfigExporter? configExporter;
        private LuaPatchLoader? luaPatches;
        private Harmony? harmony;
        private Application.LogCallback? unityLog;
        private Thread? refresher;
        private volatile bool running;
        private bool platformUrlLogged;
        private bool platformUrlForced;

        public override void Load()
        {
            host = Config.Bind("server", "host", "127.0.0.1", "OpenKleins server host");
            port = Config.Bind("server", "port", 10302, "OpenKleins server port");
            consoleUtf8 = Config.Bind("console", "utf8", true, "Use UTF-8 for the BepInEx console output");
            ConfigureConsole();

            local = new LocalNetworkServer(LogInfo);
            local.Start();
            ForcePlatformUrl();

            bridge = new GameBridge(host.Value, port.Value, LogInfo);
            bridge.Start();
            luaPatches = new LuaPatchLoader(LogInfo);
            configExporter = new ConfigExporter(bridge, luaPatches, LogInfo);
            bridge.BeforeLogin = () =>
            {
                luaPatches?.ApplyRuntimePatches();
                return configExporter?.ExportBeforeLogin() ?? false;
            };
            bridge.LoginHandled = () =>
            {
                luaPatches?.ApplyRuntimePatches();
                configExporter?.Start();
            };
            BusinessSendHook.Bridge = bridge;
            PlatformRequestHook.Log = LogInfo;
            WebRequestHook.Log = LogInfo;

            AppDomain.CurrentDomain.FirstChanceException += OnFirstChance;
            unityLog = DelegateSupport.ConvertDelegate<Application.LogCallback>(new Action<string, string, LogType>(OnUnityLog));
            Application.add_logMessageReceived(unityLog);
            running = true;
            InstallHooks(false);
            refresher = new Thread(RefreshLoop)
            {
                IsBackground = true,
                Name = "OpenKleins.Patcher"
            };
            refresher.Start();

            Log.LogInfo("OpenKleins.Patcher loaded");
        }

        public override bool Unload()
        {
            running = false;
            try
            {
                refresher?.Join(2000);
            }
            catch (Exception)
            {
            }

            AppDomain.CurrentDomain.FirstChanceException -= OnFirstChance;
            if (unityLog != null)
            {
                Application.remove_logMessageReceived(unityLog);
            }
            harmony?.UnpatchSelf();
            BusinessSendHook.Bridge = null;
            bridge?.Dispose();
            local?.Dispose();
            MainThreadDispatcher.Stop();
            return true;
        }

        private void RefreshLoop()
        {
            while (running)
            {
                Thread.Sleep(500);
                if (!running)
                {
                    return;
                }

                ForcePlatformUrl();
                configExporter?.Tick();
            }
        }

        private void ForcePlatformUrl()
        {
            if (platformUrlForced)
            {
                return;
            }

            try
            {
                var data = DataCenter.Instance;
                if (data != null && data.GameConfig != null)
                {
                    data.GameConfig.PlatfromUrl = PlatformUrlHook.LocalBaseUrl;
                    platformUrlForced = true;
                    if (!platformUrlLogged)
                    {
                        platformUrlLogged = true;
                        LogInfo("platform url forced to " + PlatformUrlHook.LocalBaseUrl);
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void InstallHooks(bool reapply)
        {
            try
            {
                harmony ??= new Harmony("openkleins.patcher.hijack");
                if (reapply)
                {
                    harmony.UnpatchSelf();
                }

                harmony.PatchAll(typeof(BusinessSendHook));
                harmony.PatchAll(typeof(PlatformRequestHook));
                harmony.PatchAll(typeof(WebRequestHook));
                harmony.PatchAll(typeof(PlatformUrlHook));
                harmony.PatchAll(typeof(LogGuardHook));
                if (!reapply)
                {
                    Log.LogInfo("business network hook installed");
                    Log.LogInfo("platform request hook installed");
                    Log.LogInfo("web request hook installed");
                    Log.LogInfo("platform url hook installed");
                    Log.LogInfo("log guard hook installed");
                }
            }
            catch (Exception ex)
            {
                Log.LogWarning("hook install failed\n" + ex);
            }
        }

        private void OnUnityLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Exception || condition.IndexOf("NullReferenceException", StringComparison.Ordinal) >= 0)
            {
                Log.LogError("unity ex: " + condition + "\n" + stackTrace);
            }
        }

        private void OnFirstChance(object? sender, FirstChanceExceptionEventArgs args)
        {
            if (args.Exception is NullReferenceException)
            {
                Log.LogError("first chance\n" + args.Exception);
            }
        }

        /// <summary>
        /// 将控制台输出代码页切换为 UTF-8
        /// </summary>
        private void ConfigureConsole()
        {
            if (!consoleUtf8.Value)
            {
                return;
            }

            try
            {
                if (SetConsoleOutputCP(65001))
                {
                    LogInfo("console output code page set to utf-8");
                }
            }
            catch (Exception ex)
            {
                LogInfo("console output code page failed, " + ex.Message);
            }
        }

        private void LogInfo(string message)
        {
            Log.LogInfo(message);
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetConsoleOutputCP(uint codePage);
    }
}














