namespace OpenKleins.Server.Extensions
{
    internal static class ConfigRowExtensions
    {
        internal static long GetLong(this ConfigRow row, string fieldName, long fallback)
        {
            if (row == null)
            {
                return fallback;
            }

            for (var i = 0; i < row.Fields.Length; i++)
            {
                var field = row.Fields[i];
                if (!string.Equals(field.Name, fieldName, StringComparison.Ordinal))
                {
                    continue;
                }

                switch ((ConfigValueKind)field.Value.Kind)
                {
                    case ConfigValueKind.Integer:
                        return field.Value.Integer;
                    case ConfigValueKind.Float:
                        return (long)field.Value.Float;
                    case ConfigValueKind.Boolean:
                        return field.Value.Boolean ? 1 : 0;
                    default:
                        return fallback;
                }
            }

            return fallback;
        }

        internal static int GetInt(this ConfigRow row, string fieldName, int fallback)
        {
            var value = row.GetLong(fieldName, fallback);
            if (value > int.MaxValue || value < int.MinValue)
            {
                return fallback;
            }

            return (int)value;
        }

        internal static string GetString(this ConfigRow row, string fieldName, string fallback)
        {
            if (row == null)
            {
                return fallback;
            }

            for (var i = 0; i < row.Fields.Length; i++)
            {
                var field = row.Fields[i];
                if (!string.Equals(field.Name, fieldName, StringComparison.Ordinal))
                {
                    continue;
                }

                if ((ConfigValueKind)field.Value.Kind == ConfigValueKind.Text)
                {
                    return field.Value.Text;
                }

                return fallback;
            }

            return fallback;
        }
    }
}





