using BepInEx.Logging;

namespace OpenKleins.Patcher.Modules
{
    internal interface IPatcherLog
    {
        void Debug(string message);

        void Info(string message);

        void Warn(string message);

        void Error(string message, Exception? exception = null);
    }

    internal sealed class PluginLog : IPatcherLog
    {
        private readonly ManualLogSource source;

        public PluginLog(ManualLogSource source)
        {
            this.source = source;
        }

        public void Debug(string message)
        {
            source.LogDebug(message);
        }

        public void Info(string message)
        {
            source.LogInfo(message);
        }

        public void Warn(string message)
        {
            source.LogWarning(message);
        }

        public void Error(string message, Exception? exception = null)
        {
            source.LogError(exception == null ? message : message + Environment.NewLine + exception);
        }
    }

    internal static class LogFields
    {
        public static string Quote(string? value)
        {
            return "\"" + (value ?? "<null>") + "\"";
        }

        public static string Err(Exception exception)
        {
            return exception.Message;
        }
    }
}
