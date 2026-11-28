using MessagePack;

namespace OpenKleins.Model.DataStructures
{
    /// <summary>
    /// 服务器保存的键值设置，例如更换场景和 BGM
    /// </summary>
    [MessagePackObject]
    public sealed class SettingEntry
    {
        [Key(0)]
        public uint Key { get; set; }

        [Key(1)]
        public uint IntValue { get; set; }

        [Key(2)]
        public string StrValue { get; set; } = string.Empty;
    }
}
