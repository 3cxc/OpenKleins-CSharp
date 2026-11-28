using System.Diagnostics;

namespace OpenKleins.Launcher
{
    /// <summary>
    /// 启动器主流程
    /// </summary>
    internal static class LauncherApp
    {
        private const string SettingsFileName = "launcher-settings.json";

        public static int Run()
        {
            var launcherRoot = AppContext.BaseDirectory;
            var settingsPath = Path.Combine(launcherRoot, SettingsFileName);
            var settings = LauncherSettings.Load(settingsPath);
            var texts = SelectLanguage(settings, settingsPath);

            var gameRoot = string.Empty;
            if (!string.IsNullOrEmpty(settings.GamePath) && Installer.ValidateGame(settings.GamePath, texts))
            {
                gameRoot = settings.GamePath;
            }

            while (string.IsNullOrEmpty(gameRoot))
            {
                gameRoot = SelectGameFolder(texts, settings.GamePath);
                if (string.IsNullOrEmpty(gameRoot))
                {
                    Console.WriteLine(texts.GameNotSelected);
                    Pause(texts);
                    return 1;
                }

                if (Installer.ValidateGame(gameRoot, texts))
                {
                    break;
                }

                if (!AskRetryGameSelection(texts))
                {
                    Pause(texts);
                    return 1;
                }

                gameRoot = string.Empty;
            }

            InstallOutcome outcome;
            Version? installedVersion;
            try
            {
                outcome = Installer.Install(gameRoot, launcherRoot, texts, out installedVersion);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                Console.WriteLine(texts.InstallFailed);
                Pause(texts);
                return 1;
            }

            if (outcome == InstallOutcome.Failed)
            {
                Pause(texts);
                return 1;
            }

            // 只有安装/更新成功后才保存游戏路径
            settings.GamePath = gameRoot;
            settings.Save(settingsPath);

            Console.WriteLine(outcome == InstallOutcome.Changed ? texts.Installed : texts.NoChanges(installedVersion));

            if (AskStartServer(texts))
            {
                StartServer(launcherRoot, texts);
            }

            return 0;
        }

        private static LauncherTexts SelectLanguage(LauncherSettings settings, string settingsPath)
        {
            if (settings.Chinese.HasValue)
            {
                return new LauncherTexts(settings.Chinese.Value);
            }

            while (true)
            {
                Console.Write(new LauncherTexts(true).SelectLanguage);
                var input = Console.ReadLine();
                if (input == null)
                {
                    return new LauncherTexts(settings.Chinese ?? true);
                }

                if (input == "1")
                {
                    settings.Chinese = true;
                    settings.Save(settingsPath);
                    return new LauncherTexts(true);
                }

                if (input == "2")
                {
                    settings.Chinese = false;
                    settings.Save(settingsPath);
                    return new LauncherTexts(false);
                }

                Console.WriteLine(new LauncherTexts(settings.Chinese ?? true).LanguageInvalid);
            }
        }

        private static string SelectGameFolder(LauncherTexts texts, string? initialPath)
        {
            return FolderPicker.SelectFolder(texts.SelectGameDescription, initialPath);
        }

        private static bool AskStartServer(LauncherTexts texts)
        {
            Console.Write(texts.StartServerQuestion);
            return ReadYes();
        }

        private static bool AskRetryGameSelection(LauncherTexts texts)
        {
            Console.Write(texts.RetryGameSelection);
            return ReadYes();
        }

        private static bool ReadYes()
        {
            var input = Console.ReadLine();
            return input != null &&
                   (input.Equals("y", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("yes", StringComparison.OrdinalIgnoreCase));
        }

        private static void StartServer(string launcherRoot, LauncherTexts texts)
        {
            var serverDir = Path.Combine(launcherRoot, "server");
            var serverExe = Path.Combine(serverDir, "OpenKleins.Server.exe");
            if (!File.Exists(serverExe))
            {
                Console.WriteLine(texts.ServerNotFound);
                Pause(texts);
                return;
            }

            try
            {
                // 在独立控制台启动服务端
                var command = "/c start \"OpenKleins Server\" \"" + serverExe + "\"";
                Process.Start(new ProcessStartInfo
                {
                    FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe",
                    Arguments = command,
                    WorkingDirectory = serverDir,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                Console.WriteLine(texts.ServerStarted);
            }
            catch (Exception ex)
            {
                Console.WriteLine(texts.ServerStartFailed + " " + ex.Message);
                Pause(texts);
            }
        }

        private static void Pause(LauncherTexts texts)
        {
            Console.WriteLine(texts.PressAnyKey);
            Console.ReadKey(true);
        }
    }
}
