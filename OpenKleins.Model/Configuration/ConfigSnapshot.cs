using MessagePack;

namespace OpenKleins.Model.Configuration
{
    /// <summary>
    /// 客户端导出的配置表快照
    /// </summary>
    [MessagePackObject]
    public sealed class ConfigSnapshot
    {
        [Key(0)]
        public string Channel { get; set; } = string.Empty;

        [Key(1)]
        public string ClientVersion { get; set; } = string.Empty;

        [Key(2)]
        public long CreatedAt { get; set; }

        [Key(3)]
        public ConfigTable[] Tables { get; set; } = System.Array.Empty<ConfigTable>();

        [Key(4)]
        public string GameBuild { get; set; } = string.Empty;
    }
}



