namespace OpenKleins.Patcher.Hijack
{
    /// <summary>
    /// 把平台配置和更新地址固定到本地 HTTP 服务
    /// </summary>
    [HarmonyPatch]
    internal static class PlatformUrlHook
    {
        public const string LocalBaseUrl = "http://127.0.0.1:10300/kleins/origin/v1/";

        [HarmonyPatch(typeof(BasePlatform), nameof(BasePlatform.GetConfigUrl))]
        private static bool PrefixConfig(ref string __result)
        {
            __result = LocalBaseUrl + "baseapi/v1/config";
            return false;
        }

        [HarmonyPatch(typeof(BasePlatform), nameof(BasePlatform.GetUpdateUrl))]
        private static bool PrefixUpdate(ref string __result)
        {
            __result = LocalBaseUrl + "baseapi/v1/update";
            return false;
        }

        [HarmonyPatch(typeof(BasePlatform), nameof(BasePlatform.GetRequestDesUrl))]
        private static bool PrefixResourceVersion(ref string __result)
        {
            __result = LocalBaseUrl + "baseapi/v1/getResVer";
            return false;
        }
    }
}
