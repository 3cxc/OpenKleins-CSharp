using OpenKleins.Patcher.Modules;

namespace OpenKleins.Patcher.Hijack
{
    /// <summary>
    /// 直接替换平台层的配置和更新请求
    /// </summary>
    [HarmonyPatch]
    internal static class PlatformRequestHook
    {
        public static IPatcherLog? Log { get; set; }

        [HarmonyPatch(typeof(BasePlatform), "RequestConfig", new Type[] { typeof(Il2CppSystem.Action<int, int, string>) })]
        private static bool PrefixConfig(Il2CppSystem.Action<int, int, string> done)
        {
            Log?.Debug("[Hooks] platform-config intercepted.");
            done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("baseapi/v1/config"));
            return false;
        }

        [HarmonyPatch(typeof(BasePlatform), "RequestUpdate", new Type[] { typeof(Il2CppSystem.Action<int, int, string>) })]
        private static bool PrefixUpdate(Il2CppSystem.Action<int, int, string> done)
        {
            Log?.Debug("[Hooks] platform-update intercepted.");
            done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("baseapi/v1/update"));
            return false;
        }

        [HarmonyPatch(typeof(BasePlatform), "Request", new Type[] { typeof(string), typeof(string), typeof(Il2CppSystem.Action<int, int, string>) })]
        private static bool PrefixRequest(string url, string data, Il2CppSystem.Action<int, int, string> done)
        {
            if (url.IndexOf("baseapi/v1/config", StringComparison.Ordinal) >= 0)
            {
                Log?.Debug("[Hooks] platform-config request intercepted.");
                done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("baseapi/v1/config"));
                return false;
            }

            if (url.IndexOf("baseapi/v1/update", StringComparison.Ordinal) >= 0
                || url.IndexOf("baseapi/v1/getResVer", StringComparison.Ordinal) >= 0)
            {
                Log?.Debug("[Hooks] platform-update request intercepted.");
                done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("baseapi/v1/update"));
                return false;
            }

            if (url.IndexOf("acc/api/acc/v1/login", StringComparison.Ordinal) >= 0)
            {
                Log?.Debug("[Hooks] platform-account intercepted.");
                done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("acc/api/acc/v1/login"));
                return false;
            }

            if (url.IndexOf("notice/api/notice/v1/getMaintainNotice", StringComparison.Ordinal) >= 0)
            {
                done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("notice/api/notice/v1/getMaintainNotice"));
                return false;
            }

            if (url.IndexOf("notice/api/notice/v1/getGeneralNotice", StringComparison.Ordinal) >= 0)
            {
                done?.Invoke(0, 200, LocalNetworkServer.BuildResponse("notice/api/notice/v1/getGeneralNotice"));
                return false;
            }

            return true;
        }
    }
}


