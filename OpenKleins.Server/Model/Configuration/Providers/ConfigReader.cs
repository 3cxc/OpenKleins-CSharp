namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 配置行读取辅助方法
    /// </summary>
    internal static class ConfigReader
    {
        public static ConfigValue? GetFieldValue(ConfigRow row, string name)
        {
            for (var i = 0; i < row.Fields.Length; i++)
            {
                if (string.Equals(row.Fields[i].Name, name, StringComparison.Ordinal))
                {
                    return row.Fields[i].Value;
                }
            }

            return null;
        }

        public static int[] GetIntArray(ConfigRow row, string name)
        {
            var value = GetFieldValue(row, name);
            if (value == null || value.Kind != (int)ConfigValueKind.Array)
            {
                return Array.Empty<int>();
            }

            var result = new int[value.Items.Length];
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = value.Items[i].Integer > int.MaxValue ? 0 : (int)value.Items[i].Integer;
            }

            return result;
        }

        public static long GetNestedLong(ConfigValue value, string name, long fallback)
        {
            if (value.Fields == null)
            {
                return fallback;
            }

            for (var i = 0; i < value.Fields.Length; i++)
            {
                if (string.Equals(value.Fields[i].Name, name, StringComparison.Ordinal))
                {
                    return value.Fields[i].Value.Integer;
                }
            }

            return fallback;
        }
    }
}

