namespace OpenKleins.Server.Model.Logging
{
    public static class Log
    {
        public static ServerLogWriter? Writer { get; set; }

#if DEBUG
        public static void Debug(string message)
        {
            Writer?.WriteDebug(message);
        }
#endif

        public static void Print(string message)
        {
            Writer?.WriteInformation(message);
        }

        public static void PrintWarning(string message)
        {
            Writer?.WriteWarning(message);
        }

        public static void PrintErr(string message, Exception? ex = null)
        {
            Writer?.WriteError(message, ex);
        }
    }
}
