using MessagePack;

namespace OpenKleins.Model.Configuration
{
    /// <summary>
    /// 单张配置表
    /// </summary>
    [MessagePackObject]
    public sealed class ConfigTable
    {
        [Key(0)]
        public string Name { get; set; } = string.Empty;

        [Key(1)]
        public ConfigRow[] Rows { get; set; } = Array.Empty<ConfigRow>();
    }
}



