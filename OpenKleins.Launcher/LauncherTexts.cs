namespace OpenKleins.Launcher
{
    /// <summary>
    /// 启动器文本
    /// </summary>
    internal sealed class LauncherTexts
    {
        public LauncherTexts(bool chinese)
        {
            Chinese = chinese;
        }

        public bool Chinese { get; }

        public string SelectLanguage => "请选择语言 / Select language\n  1. 中文\n  2. English\n> ";

        public string LanguageInvalid => Chinese ? "请输入 1 或 2" : "Please enter 1 or 2.";

        public string SelectGameTitle => Chinese ? "选择游戏目录" : "Select game folder";

        public string SelectGameDescription => Chinese ? "请选择游戏根目录" : "Select the game installation folder";

        public string GameNotSelected => Chinese ? "未选择游戏目录." : "No game folder selected. Exiting.";

        public string GameFolderInvalid => Chinese ? "未找到游戏." : "Game not found.";

        public string GameFolderMissing => Chinese ? "游戏目录不存在." : "The game folder does not exist.";

        public string RetryGameSelection => Chinese ? "是否重新选择游戏目录? (Y/N): " : "Choose another game folder? (Y/N): ";

        public string PayloadMissing => Chinese ? "启动器目录缺少 loader 或 plugin 目录." : "The launcher is missing the loader or plugin directory.";

        public string LoaderFailed => Chinese ? "BepInEx 安装失败." : "Failed to install BepInEx.";

        public string InstallFailed => Chinese ? "安装或更新失败 请关闭游戏后重试." : "Install or update failed. Close the game and try again.";

        public string PatcherInstallFailed => Chinese ? "补丁器安装失败." : "Failed to install Patcher.";

        public string Installed => Chinese ? "安装完成." : "Installation complete.";

        public string NoChanges(Version? version) => Chinese
            ? "无需安装，目标文件已是最新版本" + (version != null ? " (" + version + ")." : ".")
            : "Nothing to install. Target files are already up to date" + (version != null ? " (" + version + ")." : ".");

        public string Updating => Chinese ? "检测到较新的补丁器，正在更新." : "A newer Patcher was found. Updating.";

        public string AlreadyLatest => Chinese ? "补丁器已是最新版本." : "Patcher is already up to date.";

        public string StartServerQuestion => Chinese ? "是否启动服务器? (Y/N): " : "Start the server? (Y/N): ";

        public string ServerNotFound => Chinese ? "未找到服务器程序，无法启动服务器." : "server/OpenKleins.Server.exe was not found. The server was not started.";

        public string ServerStarted => Chinese ? "服务器已启动." : "The server has been started.";

        public string ServerStartFailed => Chinese ? "服务器启动失败." : "Failed to start the server.";

        public string PressAnyKey => Chinese ? "按任意键退出..." : "Press any key to exit...";

        public string Yes => Chinese ? "Y" : "Y";

        public string No => Chinese ? "N" : "N";
    }
}
