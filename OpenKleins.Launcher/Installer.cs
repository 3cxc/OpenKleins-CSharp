using System.Reflection;

namespace OpenKleins.Launcher
{
    /// <summary>
    /// 安装结果
    /// </summary>
    internal enum InstallOutcome
    {
        Failed,
        Unchanged,
        Changed
    }

    /// <summary>
    /// 将 BepInEx 和补丁器安装到游戏目录
    /// </summary>
    internal static class Installer
    {
        private static readonly string[] GameExecutables = { "环行旅舍.exe" };

        public static bool ValidateGame(string gameRoot, LauncherTexts texts)
        {
            if (!Directory.Exists(gameRoot))
            {
                Console.WriteLine(texts.GameFolderMissing);
                return false;
            }

            if (!File.Exists(Path.Combine(gameRoot, "GameAssembly.dll")) ||
                !File.Exists(Path.Combine(gameRoot, "UnityPlayer.dll")) ||
                !HasGameExecutable(gameRoot))
            {
                Console.WriteLine(texts.GameFolderInvalid);
                return false;
            }

            return true;
        }

        public static InstallOutcome Install(string gameRoot, string launcherRoot, LauncherTexts texts, out Version? installedVersion)
        {
            installedVersion = null;
            if (!ValidateGame(gameRoot, texts))
            {
                return InstallOutcome.Failed;
            }

            var loaderRoot = Path.Combine(launcherRoot, "loader");
            var pluginRoot = Path.Combine(launcherRoot, "plugin");
            if (!Directory.Exists(loaderRoot) || !Directory.Exists(pluginRoot))
            {
                Console.WriteLine(texts.PayloadMissing);
                return InstallOutcome.Failed;
            }

            var changed = false;
            var bepInEx = Path.Combine(gameRoot, "BepInEx");
            if (!Directory.Exists(bepInEx))
            {
                if (!InstallLoader(gameRoot, loaderRoot))
                {
                    Console.WriteLine(texts.LoaderFailed);
                    return InstallOutcome.Failed;
                }

                changed = true;
            }

            if (!InstallPatcher(gameRoot, pluginRoot, texts, out var patcherChanged, out installedVersion))
            {
                return InstallOutcome.Failed;
            }

            changed |= patcherChanged;
            if (InstallDescriptionFile(gameRoot))
            {
                changed = true;
            }

            return changed ? InstallOutcome.Changed : InstallOutcome.Unchanged;
        }

        private static bool HasGameExecutable(string gameRoot)
        {
            for (var i = 0; i < GameExecutables.Length; i++)
            {
                if (File.Exists(Path.Combine(gameRoot, GameExecutables[i])))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool InstallLoader(string gameRoot, string loaderRoot)
        {
            var required = new[]
            {
                Path.Combine(loaderRoot, "winhttp.dll"),
                Path.Combine(loaderRoot, "BepInEx", "core", "BepInEx.Unity.IL2CPP.dll"),
                Path.Combine(loaderRoot, "dotnet", "coreclr.dll")
            };

            for (var i = 0; i < required.Length; i++)
            {
                if (!File.Exists(required[i]))
                {
                    return false;
                }
            }

            CopyDirectory(loaderRoot, gameRoot);
            return true;
        }

        private static bool InstallPatcher(string gameRoot, string pluginRoot, LauncherTexts texts, out bool changed, out Version? installedVersion)
        {
            changed = false;
            installedVersion = null;
            var payloadPatcher = Path.Combine(pluginRoot, "OpenKleins.Patcher.dll");
            if (!File.Exists(payloadPatcher))
            {
                Console.WriteLine(texts.PatcherInstallFailed);
                return false;
            }

            var installedDir = Path.Combine(gameRoot, "BepInEx", "plugins", "OpenKleins");
            var installedPatcher = Path.Combine(installedDir, "OpenKleins.Patcher.dll");
            if (File.Exists(installedPatcher))
            {
                var currentVersion = ReadVersion(installedPatcher);
                var payloadVersion = ReadVersion(payloadPatcher);
                if (currentVersion != null && payloadVersion != null && currentVersion >= payloadVersion)
                {
                    installedVersion = currentVersion;
                    return true;
                }

                Console.WriteLine(texts.Updating);
            }

            Directory.CreateDirectory(installedDir);
            CopyDirectory(pluginRoot, installedDir);
            changed = true;
            installedVersion = ReadVersion(installedPatcher);
            return File.Exists(installedPatcher);
        }

        private static Version? ReadVersion(string path)
        {
            try
            {
                return AssemblyName.GetAssemblyName(path).Version;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void CopyDirectory(string source, string destination)
        {
            Directory.CreateDirectory(destination);
            var files = Directory.GetFiles(source, "*", SearchOption.AllDirectories);
            for (var i = 0; i < files.Length; i++)
            {
                var relative = Path.GetRelativePath(source, files[i]);
                var target = Path.Combine(destination, relative);
                var targetDir = Path.GetDirectoryName(target);
                if (!string.IsNullOrEmpty(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                File.Copy(files[i], target, true);
            }
        }

        private static bool InstallDescriptionFile(string gameRoot)
        {
            var target = Path.Combine(gameRoot, "Win", "File_res", "DescriptionFile.json");
            if (File.Exists(target))
            {
                return false;
            }

            var dataRoot = FindDataDirectory(gameRoot);
            if (dataRoot.Length == 0)
            {
                return false;
            }

            var source = Path.Combine(dataRoot, "StreamingAssets", "DescriptionFile.json");
            if (!File.Exists(source))
            {
                return false;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source, target, false);
            return true;
        }

        private static string FindDataDirectory(string gameRoot)
        {
            var expected = Path.Combine(gameRoot, "环行旅舍_Data");
            if (File.Exists(Path.Combine(expected, "resources.assets")))
            {
                return expected;
            }

            var candidates = Directory.GetDirectories(gameRoot, "*_Data");
            for (var i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(Path.Combine(candidates[i], "resources.assets")))
                {
                    return candidates[i];
                }
            }

            return string.Empty;
        }
    }
}
