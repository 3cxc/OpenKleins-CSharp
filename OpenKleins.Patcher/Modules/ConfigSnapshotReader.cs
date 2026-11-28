namespace OpenKleins.Patcher.Modules
{
    internal static class ConfigSnapshotReader
    {
        public static ConfigSnapshot Read(string path)
        {
            return ReadJson(File.ReadAllText(path));
        }

        public static ConfigSnapshot ReadJson(string json)
        {
            var root = JsonMapper.ToObject<JsonData>(json);
            var snapshot = new ConfigSnapshot
            {
                Channel = GetString(root, "channel", "steam"),
                ClientVersion = GetString(root, "clientVersion", "1.5.0"),
                CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };

            var tables = new List<ConfigTable>();
            var tableArray = root["tables"];
            if (tableArray != null && tableArray.IsArray)
            {
                for (var i = 0; i < tableArray.Count; i++)
                {
                    var table = ReadTable(tableArray[i]);
                    if (table.Rows.Length > 0)
                    {
                        tables.Add(table);
                    }
                }
            }

            snapshot.Tables = tables.ToArray();
            return snapshot;
        }

        private static ConfigTable ReadTable(JsonData element)
        {
            var table = new ConfigTable
            {
                Name = GetString(element, "name", string.Empty)
            };

            var rows = new List<ConfigRow>();
            var rowData = element["rows"];
            if (rowData != null && rowData.IsObject)
            {
                var sequential = 0;
                foreach (var key in EnumerateKeys(rowData))
                {
                    sequential++;
                    var row = ReadRow(key, rowData[key], sequential);
                    if (row.Fields.Length > 0)
                    {
                        rows.Add(row);
                    }
                }
            }

            table.Rows = rows.ToArray();
            return table;
        }

        private static ConfigRow ReadRow(string key, JsonData element, int sequential)
        {
            return new ConfigRow
            {
                Index = ParseIndex(key, sequential, element),
                Fields = ReadFields(element)
            };
        }

        private static ConfigField[] ReadFields(JsonData element)
        {
            if (element == null || !element.IsObject)
            {
                return Array.Empty<ConfigField>();
            }

            var fields = new List<ConfigField>();
            foreach (var key in EnumerateKeys(element))
            {
                fields.Add(new ConfigField
                {
                    Name = key,
                    Value = ReadValue(element[key])
                });
            }

            return fields.ToArray();
        }

        private static ConfigValue ReadValue(JsonData element)
        {
            if (element == null)
            {
                return new ConfigValue { Kind = (int)ConfigValueKind.None };
            }

            if (element.IsBoolean)
            {
                return new ConfigValue { Kind = (int)ConfigValueKind.Boolean, Boolean = (bool)element };
            }

            if (element.IsString)
            {
                return new ConfigValue { Kind = (int)ConfigValueKind.Text, Text = (string)element };
            }

            if (element.IsInt)
            {
                return new ConfigValue { Kind = (int)ConfigValueKind.Integer, Integer = (int)element };
            }

            if (element.IsLong)
            {
                return new ConfigValue { Kind = (int)ConfigValueKind.Integer, Integer = (long)element };
            }

            if (element.IsDouble)
            {
                return new ConfigValue { Kind = (int)ConfigValueKind.Float, Float = (double)element };
            }

            if (element.IsArray)
            {
                var items = new ConfigValue[element.Count];
                for (var i = 0; i < element.Count; i++)
                {
                    items[i] = ReadValue(element[i]);
                }

                return new ConfigValue { Kind = (int)ConfigValueKind.Array, Items = items };
            }

            if (element.IsObject)
            {
                return new ConfigValue
                {
                    Kind = (int)ConfigValueKind.Table,
                    Fields = ReadFields(element)
                };
            }

            return new ConfigValue { Kind = (int)ConfigValueKind.None };
        }

        private static int ParseIndex(string key, int sequential, JsonData element)
        {
            if (int.TryParse(key, out var index))
            {
                return index;
            }

            if (element != null && element.IsObject)
            {
                var id = element["id"];
                if (id != null && id.IsInt)
                {
                    return (int)id;
                }

                if (id != null && id.IsLong)
                {
                    return (int)(long)id;
                }

                var upper = element["ID"];
                if (upper != null && upper.IsInt)
                {
                    return (int)upper;
                }

                if (upper != null && upper.IsLong)
                {
                    return (int)(long)upper;
                }
            }

            return sequential;
        }

        private static IEnumerable<string> EnumerateKeys(JsonData element)
        {
            var keys = element.Keys;
            var array = new Il2CppStringArray(keys.Count);
            keys.CopyTo(array, 0);
            var result = new string[array.Length];
            for (var i = 0; i < array.Length; i++)
            {
                result[i] = array[i];
            }

            return result;
        }

        private static string GetString(JsonData element, string name, string fallback)
        {
            if (element == null)
            {
                return fallback;
            }

            var value = element[name];
            if (value != null && value.IsString)
            {
                return (string)value;
            }

            return fallback;
        }
    }
}
