using OpenKleins.Patcher.Modules;
using OpenKleins.Patcher.Patches.Metadata;

namespace OpenKleins.Patcher.Hijack
{
    /// <summary>
    /// 拦截游戏平台层的 HTTP 请求, 直接返回本地响应
    /// </summary>
    [GamePatch(nameof(WebRequestHook), order: 20)]
    [HarmonyPatch]
    internal static class WebRequestHook
    {
        public static IPatcherLog? Log { get; set; }

        [HarmonyPatch(typeof(WebRequests), "PostCallWithSignAsync", new Type[]
        {
            typeof(string),
            typeof(string),
            typeof(string),
            typeof(Il2CppSystem.Action<int, int, string>)
        })]
        [HarmonyPrefix]
        private static bool PrefixSigned(string url, string data, string signKey, Il2CppSystem.Action<int, int, string> done)
        {
            var body = Select(url);
            if (body == null)
            {
                return true;
            }

            Log?.Debug($"[Hooks] web intercepted url: {LogFields.Quote(url)}");
            done?.Invoke(3, 200, body);
            return false;
        }

        [HarmonyPatch(typeof(WebRequests), "PostCallAsync", new Type[]
        {
            typeof(string),
            typeof(string),
            typeof(Il2CppSystem.Action<int, int, string>)
        })]
        [HarmonyPrefix]
        private static bool PrefixAsync(string url, string data, Il2CppSystem.Action<int, int, string> done)
        {
            var body = Select(url);
            if (body == null)
            {
                return true;
            }

            Log?.Debug($"[Hooks] web intercepted url: {LogFields.Quote(url)}");
            done?.Invoke(3, 200, body);
            return false;
        }

        private static string? Select(string url)
        {
            if (url.IndexOf("baseapi/v1/config", StringComparison.Ordinal) >= 0)
            {
                return LocalNetworkServer.BuildResponse("baseapi/v1/config");
            }

            if (url.IndexOf("baseapi/v1/update", StringComparison.Ordinal) >= 0
                || url.IndexOf("baseapi/v1/getResVer", StringComparison.Ordinal) >= 0)
            {
                return LocalNetworkServer.BuildResponse("baseapi/v1/update");
            }

            if (url.IndexOf("acc/api/acc/v1/login", StringComparison.Ordinal) >= 0)
            {
                return LocalNetworkServer.BuildResponse("acc/api/acc/v1/login");
            }

            if (url.IndexOf("/acc/api/acc/v1/thirdLogin", StringComparison.Ordinal) >= 0)
            {
                return LocalNetworkServer.BuildResponse("/acc/api/acc/v1/thirdLogin");
            }

            if (url.IndexOf("notice/api/notice/v1/getMaintainNotice", StringComparison.Ordinal) >= 0)
            {
                return LocalNetworkServer.BuildResponse("notice/api/notice/v1/getMaintainNotice");
            }

            if (url.IndexOf("notice/api/notice/v1/getGeneralNotice", StringComparison.Ordinal) >= 0)
            {
                return LocalNetworkServer.BuildResponse("notice/api/notice/v1/getGeneralNotice");
            }

            return null;
        }
    }
}


