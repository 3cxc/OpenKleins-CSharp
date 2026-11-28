using System.Globalization;

namespace OpenKleins.Server.Model.Configuration.Launch
{
    public sealed class ServerLaunchOptions
    {

        public bool ShowHelp { get; init; }
        public int Port { get; init; }
        public string BindAddress { get; init; } = "0.0.0.0";
        public string DataDirectory { get; init; } = string.Empty;
        public string Channel { get; init; } = string.Empty;

        public static string Usage =>
                    """
            Startup parameters:
              --port <port>         Listening port (default 10302).
              --bind-address <ip>   Listening address (default 0.0.0.0).
              --data-dir <path>     Data directory (default data).
              --channel             Client channel (default steam).
              --help                Show this help.
            """;

        /// <summary>
        /// 解析启动参数
        /// </summary>
        public static ServerLaunchOptions Parse(string[] args)
        {
            bool showHelp = false;
            int port = 10302;
            string bindAddress = "0.0.0.0";

            string dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
            string channel = "steam";

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                switch (arg)
                {
                    case "--help":
                    case "-h":
                        showHelp = true;
                        break;
                    case "--port":
                        port = ParseInt(TakeValue(args, ref i, arg));
                        break;
                    case "--bind-address":
                        bindAddress = TakeValue(args, ref i, arg);
                        break;
                    case "--data-dir":
                        dataDirectory = TakeValue(args, ref i, arg);
                        break;
                    case "--channel":
                        channel = TakeValue(args, ref i, arg);
                        break;
                    default:
                        throw new ArgumentException($"Unknown startup parameter: {arg}.");
                }
            }

            if (!IsSafeChannel(channel))
            {
                throw new ArgumentException("Channel contains invalid characters.");
            }

            return new ServerLaunchOptions
            {
                ShowHelp = showHelp,
                Port = port,
                BindAddress = bindAddress,
                DataDirectory = dataDirectory,
                Channel = channel
            };
        }

        private static bool IsSafeChannel(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "." || value == "..")
            {
                return false;
            }

            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (!char.IsLetterOrDigit(c) && c != '_' && c != '-' && c != '.')
                {
                    return false;
                }
            }

            return true;
        }

        private static string TakeValue(string[] args, ref int index, string name)
        {
            if (index + 1 >= args.Length)
                throw new ArgumentException($"Parameter {name} is missing a value.");
            return args[++index];
        }

        private static int ParseInt(string value)
        {
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
                throw new ArgumentException($"Parameter value is not a valid integer: {value}.");
            return result;
        }
    }
}
