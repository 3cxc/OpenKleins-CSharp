using MessagePack;

namespace OpenKleins.Model.Configuration
{
    /// <summary>
    /// 行内字段
    /// </summary>
    [MessagePackObject]
    public sealed class ConfigField
    {
        [Key(0)]
        public string Name { get; set; } = string.Empty;

        [Key(1)]
        public ConfigValue Value { get; set; } = new ConfigValue();
    }
}



