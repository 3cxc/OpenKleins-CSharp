using Serilog;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenKleins.Server.Model.Logging
{
    /// <summary>
    /// 服务器日志记录器
    /// </summary>
    public class ServerLogWriter
    {
        private readonly ILogger _logger;

        public ServerLogWriter(bool localMode = false, string? logDirectory = null, ILogger? logger = null)
        {
            if (logger != null)
            {
                _logger = logger;
                return;
            }

            string logPath = "logs/server.log";
            if (logDirectory != null)
            {
                logPath = logDirectory;
            }

            var configuration = new LoggerConfiguration()
#if DEBUG
                .MinimumLevel.Debug()
#else
                .MinimumLevel.Information()
#endif
                .WriteTo.File(
                    logPath,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level:u3}] {Message}{NewLine}{Exception}");

            if (!localMode)
            {
                configuration.WriteTo.Console(outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level:u3}] {Message}{NewLine}{Exception}");
            }

            _logger = configuration.CreateLogger();
        }

#if DEBUG
        public void WriteDebug(string message)
        {
            _logger.Debug(message);
        }
#endif

        public void WriteInformation(string message)
        {
            _logger.Information(message);
        }

        public void WriteWarning(string message)
        {
            _logger.Warning(message);
        }

        public void WriteError(string message, Exception? ex = null)
        {
            if (ex != null)
            {
                var formatted = FormatExceptionWithoutFullPaths(ex, message);
                _logger.Error(formatted);
            }
            else
            {
                _logger.Error(message);
            }
        }

        private static string FormatExceptionWithoutFullPaths(Exception ex, string? prefixMessage = null)
        {
            var sb = new StringBuilder();

            // 异常信息
            sb.Append($"{prefixMessage}: {ex.GetType().FullName}: {ex.Message}");
            sb.AppendLine();

            // 仅保留文件名
            if (ex.StackTrace != null)
            {
                var lines = ex.StackTrace.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var match = Regex.Match(line, @"at (.+) in (.+):line (\d+)");
                    if (match.Success)
                    {
                        var method = match.Groups[1].Value;
                        var fullPath = match.Groups[2].Value;
                        var lineNum = match.Groups[3].Value;
                        var fileName = Path.GetFileName(fullPath);
                        sb.AppendLine($"   at {method} in {fileName}:line {lineNum}");
                    }
                    else
                    {
                        sb.AppendLine($"   {line.Trim()}");
                    }
                }
            }

            if (ex.InnerException != null)
            {
                sb.AppendLine(" --- End of inner ex stack trace ---");
                sb.Append(FormatExceptionWithoutFullPaths(ex.InnerException, "Inner ex"));
            }

            return sb.ToString();
        }
    }
}
