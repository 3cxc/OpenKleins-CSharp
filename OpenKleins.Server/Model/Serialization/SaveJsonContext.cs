using OpenKleins.Server.Model.Configuration;
using System.Text.Json.Serialization;

namespace OpenKleins.Server.Model.Serialization
{
    /// <summary>
    /// 存档序列化源生成器
    /// </summary>
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(SaveFile))]
    internal partial class SaveJsonContext : JsonSerializerContext
    {
    }
}

