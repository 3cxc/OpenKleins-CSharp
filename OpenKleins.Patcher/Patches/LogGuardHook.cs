using OpenKleins.Patcher.Patches.Metadata;

namespace OpenKleins.Patcher.Hijack
{
    /// <summary>
    /// 避免异常上报本身再次崩溃
    /// </summary>
    [GamePatch(nameof(LogGuardHook), order: 30)]
    [HarmonyPatch]
    internal static class LogGuardHook
    {
        [HarmonyPatch(typeof(UploadToLogServer), nameof(UploadToLogServer.RegisterExceptionHandler))]
        [HarmonyPrefix]
        private static bool PrefixRegister()
        {
            return false;
        }

        [HarmonyPatch(typeof(BasePlatform), "GetLogUrl", new Type[0])]
        [HarmonyPrefix]
        private static bool PrefixLogUrl(ref string __result)
        {
            __result = "http://127.0.0.1:10300/log";
            return false;
        }

        [HarmonyPatch(typeof(UploadToLogServer), "PostToPlatform", new Type[] { typeof(string) })]
        [HarmonyPrefix]
        private static bool PrefixPost(string json)
        {
            return false;
        }

        [HarmonyPatch(typeof(UploadToLogServer), "_reportException", new Type[] { typeof(bool), typeof(string), typeof(string) })]
        [HarmonyPrefix]
        private static bool PrefixReport(bool uncaught, string reason, string stackTrace)
        {
            return false;
        }

        [HarmonyPatch(typeof(UploadToLogServer), "_HandleException", new Type[]
        {
            typeof(LogType),
            typeof(string),
            typeof(string),
            typeof(string),
            typeof(bool)
        })]
        [HarmonyPrefix]
        private static bool PrefixHandle(LogType logLevel, string name, string message, string stackTrace, bool uncaught)
        {
            return false;
        }
    }
}
