using MessagePack;

namespace OpenKleins.Model.Configuration
{
    /// <summary>
    /// 配置值
    /// </summary>
    [MessagePackObject]
    public sealed class ConfigValue
    {
        [Key(0)]
        public int Kind { get; set; }

        [Key(1)]
        public long Integer { get; set; }

        [Key(2)]
        public double Float { get; set; }

        [Key(3)]
        public string Text { get; set; } = string.Empty;

        [Key(4)]
        public bool Boolean { get; set; }

        [Key(5)]
        public ConfigValue[] Items { get; set; } = System.Array.Empty<ConfigValue>();

        [Key(6)]
        public ConfigField[] Fields { get; set; } = System.Array.Empty<ConfigField>();
    }
}



