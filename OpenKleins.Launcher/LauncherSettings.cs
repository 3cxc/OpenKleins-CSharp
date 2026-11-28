using System.Text.Json;

namespace OpenKleins.Launcher
{
    /// <summary>
    /// 启动器本地设置
    /// </summary>
    internal sealed class LauncherSettings
    {
        public bool? Chinese { get; set; }

        public string? GamePath { get; set; }

        public static LauncherSettings Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new LauncherSettings();
                }

                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var root = document.RootElement;
                var settings = new LauncherSettings();
                if (root.TryGetProperty("Chinese", out var chinese) &&
                    (chinese.ValueKind == JsonValueKind.True || chinese.ValueKind == JsonValueKind.False))
                {
                    settings.Chinese = chinese.GetBoolean();
                }

                if (root.TryGetProperty("GamePath", out var gamePath) && gamePath.ValueKind == JsonValueKind.String)
                {
                    settings.GamePath = gamePath.GetString();
                }

                return settings;
            }
            catch (Exception)
            {
                return new LauncherSettings();
            }
        }

        public void Save(string path)
        {
            try
            {
                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using var stream = new MemoryStream();
                using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
                {
                    writer.WriteStartObject();
                    if (Chinese.HasValue)
                    {
                        writer.WriteBoolean("Chinese", Chinese.Value);
                    }

                    if (!string.IsNullOrEmpty(GamePath))
                    {
                        writer.WriteString("GamePath", GamePath);
                    }

                    writer.WriteEndObject();
                }

                var tempPath = path + ".tmp";
                File.WriteAllBytes(tempPath, stream.ToArray());
                File.Move(tempPath, path, true);
            }
            catch (Exception)
            {
            }
        }
    }
}
