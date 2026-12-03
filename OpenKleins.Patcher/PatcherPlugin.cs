using OpenKleins.Patcher.Hijack;
using OpenKleins.Patcher.Modules;
using System.Runtime.InteropServices;

namespace OpenKleins.Patcher
{
    [BepInPlugin("openkleins.patcher", "OpenKleins.Patcher", "0.2.0")]
    public sealed class PatcherPlugin : BasePlugin
    {
        private const int FirstChanceSampleLimit = 3;

        private ConfigEntry<string> host = null!;
        private ConfigEntry<int> port = null!;
        private ConfigEntry<bool> consoleUtf8 = null!;
        private IPatcherLog log = null!;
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
        private int firstChanceCount;

        [ThreadStatic] private static bool loggingFirstChance;

        public override void Load()
        {
            log = new PluginLog(Log);

            host = Config.Bind("server", "host", "127.0.0.1", "OpenKleins server host");
            port = Config.Bind("server", "port", 10302, "OpenKleins server port");
            consoleUtf8 = Config.Bind("console", "utf8", true, "Use UTF-8 for the BepInEx console output");
            ConfigureConsole();

            var version = typeof(PatcherPlugin).Assembly.GetName().Version?.ToString(4) ?? "0.0.0.0";
            log.Info($"[Core] Plugin version: {version}, Server: {host.Value}:{port.Value}, ConsoleUtf8: {consoleUtf8.Value}");

            local = new LocalNetworkServer(log);
            local.Start();
            ForcePlatformUrl();

            bridge = new GameBridge(host.Value, port.Value, log);
            bridge.Start();
            luaPatches = new LuaPatchLoader(log);
            configExporter = new ConfigExporter(bridge, luaPatches, log);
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
            PlatformRequestHook.Log = log;
            WebRequestHook.Log = log;

            AppDomain.CurrentDomain.FirstChanceException += OnFirstChance;
            unityLog = DelegateSupport.ConvertDelegate<Application.LogCallback>(new Action<string, string, LogType>(OnUnityLog));
            Application.add_logMessageReceived(unityLog);
            running = true;
            InstallHooks();
            refresher = new Thread(RefreshLoop)
            {
                IsBackground = true,
                Name = "OpenKleins.Patcher"
            };
            refresher.Start();

            log.Info("[Core] ready.");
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

            var suppressed = Volatile.Read(ref firstChanceCount) - FirstChanceSampleLimit;
            if (suppressed > 0)
            {
                log.Info($"[Unity] nre suppressed (total={suppressed}).");
            }

            log.Info("[Core] unloaded.");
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
                        log.Info($"[Core] platform-url forced url: {LogFields.Quote(PlatformUrlHook.LocalBaseUrl)}.");
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void InstallHooks()
        {
            try
            {
                harmony ??= new Harmony("openkleins.patcher.hijack");

                harmony.PatchAll(typeof(BusinessSendHook));
                harmony.PatchAll(typeof(PlatformRequestHook));
                harmony.PatchAll(typeof(WebRequestHook));
                harmony.PatchAll(typeof(PlatformUrlHook));
                harmony.PatchAll(typeof(LogGuardHook));

                log.Info("[Hooks] business hook installed.");
                log.Info("[Hooks] platform-request hook installed.");
                log.Info("[Hooks] web-request hook installed.");
                log.Info("[Hooks] platform-url hook installed.");
                log.Info("[Hooks] log-guard hook installed.");
            }
            catch (Exception ex)
            {
                log.Error("[Hooks] install failed: ", ex);
            }
        }

        private void OnUnityLog(string condition, string stackTrace, LogType type)
        {
            if (type != LogType.Exception)
            {
                return;
            }

            log.Error("[Unity] exception" + Environment.NewLine + condition + Environment.NewLine + stackTrace);
        }

        private void OnFirstChance(object? sender, FirstChanceExceptionEventArgs args)
        {
            if (args.Exception is not NullReferenceException || loggingFirstChance)
            {
                return;
            }

            var count = Interlocked.Increment(ref firstChanceCount);
            if (count > FirstChanceSampleLimit)
            {
                return;
            }

            loggingFirstChance = true;
            try
            {
                if (count == 1)
                {
                    log.Warn($"[Unity] first-chance NullReferenceException: sampling first {FirstChanceSampleLimit}, later occurrences suppressed.");
                }

                log.Warn("[Unity] nre sample #" + count + Environment.NewLine + args.Exception);
            }
            finally
            {
                loggingFirstChance = false;
            }
        }

        /// <summary>
        /// 将控制台输出代码页切换为 UTF-8，仅在 Windows 控制台生效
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
                    log.Debug("[Core] console-code-page=65001.");
                }
            }
            catch (Exception ex)
            {
                log.Debug($"[Core] console-code-page unchanged {LogFields.Err(ex)}.");
            }
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetConsoleOutputCP(uint codePage);
    }
}
