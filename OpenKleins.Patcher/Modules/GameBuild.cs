namespace OpenKleins.Patcher.Modules
{
    /// <summary>
    /// 当前游戏构建标识
    /// </summary>
    internal static class GameBuild
    {
        /// <summary>
        /// 每次调用时解析, 避免在 Unity 初始化完成前缓存到空值
        /// </summary>
        public static string Resolve()
        {
            try
            {
                var guid = Application.buildGUID;
                if (!string.IsNullOrEmpty(guid))
                {
                    return guid;
                }
            }
            catch (Exception)
            {
            }

            try
            {
                var version = Application.version;
                if (!string.IsNullOrEmpty(version))
                {
                    return version;
                }
            }
            catch (Exception)
            {
            }

            return string.Empty;
        }
    }
}
