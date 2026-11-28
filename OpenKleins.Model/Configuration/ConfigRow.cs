using MessagePack;

namespace OpenKleins.Model.Configuration
{
    /// <summary>
    /// 配置表的一行
    /// </summary>
    [MessagePackObject]
    public sealed class ConfigRow
    {
        [Key(0)]
        public int Index { get; set; }

        [Key(1)]
        public ConfigField[] Fields { get; set; } = System.Array.Empty<ConfigField>();
    }
}



