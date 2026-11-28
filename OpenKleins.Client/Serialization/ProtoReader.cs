namespace OpenKleins.Client.Serialization
{
    internal readonly struct ProtoField
    {
        public ProtoField(int field, int wire, ulong varint, byte[] bytes)
        {
            Field = field;
            Wire = wire;
            Varint = varint;
            Bytes = bytes;
        }

        public int Field { get; }

        public int Wire { get; }

        public ulong Varint { get; }

        public byte[] Bytes { get; }
    }

    internal static class ProtoReader
    {
        public static List<ProtoField> ReadFields(byte[] body)
        {
            var fields = new List<ProtoField>();
            if (body == null || body.Length == 0)
            {
                return fields;
            }

            var offset = 0;
            while (offset < body.Length)
            {
                if (!TryReadVarint(body, ref offset, out var key))
                {
                    break;
                }

                var field = (int)(key >> 3);
                var wire = (int)(key & 7);
                if (wire == 0)
                {
                    if (!TryReadVarint(body, ref offset, out var value))
                    {
                        break;
                    }

                    fields.Add(new ProtoField(field, wire, value, Array.Empty<byte>()));
                }
                else if (wire == 2)
                {
                    if (!TryReadVarint(body, ref offset, out var length) || length > int.MaxValue)
                    {
                        break;
                    }

                    var count = (int)length;
                    if (offset + count > body.Length)
                    {
                        break;
                    }

                    var bytes = new byte[count];
                    Buffer.BlockCopy(body, offset, bytes, 0, count);
                    offset += count;
                    fields.Add(new ProtoField(field, wire, 0, bytes));
                }
                else if (wire == 5)
                {
                    if (offset + 4 > body.Length)
                    {
                        break;
                    }

                    var bytes = new byte[4];
                    Buffer.BlockCopy(body, offset, bytes, 0, 4);
                    offset += 4;
                    fields.Add(new ProtoField(field, wire, 0, bytes));
                }
                else if (wire == 1)
                {
                    if (offset + 8 > body.Length)
                    {
                        break;
                    }

                    var bytes = new byte[8];
                    Buffer.BlockCopy(body, offset, bytes, 0, 8);
                    offset += 8;
                    fields.Add(new ProtoField(field, wire, 0, bytes));
                }
                else
                {
                    break;
                }
            }

            return fields;
        }

        public static ulong GetVarint(List<ProtoField> fields, int field, ulong fallback)
        {
            for (var i = 0; i < fields.Count; i++)
            {
                if (fields[i].Field == field && fields[i].Wire == 0)
                {
                    return fields[i].Varint;
                }
            }

            return fallback;
        }

        public static string GetString(List<ProtoField> fields, int field)
        {
            for (var i = 0; i < fields.Count; i++)
            {
                if (fields[i].Field == field && fields[i].Wire == 2)
                {
                    return System.Text.Encoding.UTF8.GetString(fields[i].Bytes);
                }
            }

            return string.Empty;
        }

        public static byte[] GetBytes(List<ProtoField> fields, int field)
        {
            for (var i = 0; i < fields.Count; i++)
            {
                if (fields[i].Field == field && fields[i].Wire == 2)
                {
                    return fields[i].Bytes;
                }
            }

            return Array.Empty<byte>();
        }

        private static bool TryReadVarint(byte[] data, ref int offset, out ulong value)
        {
            value = 0;
            var shift = 0;
            while (offset < data.Length)
            {
                var current = data[offset++];
                value |= (ulong)(current & 0x7F) << shift;
                if ((current & 0x80) == 0)
                {
                    return true;
                }

                shift += 7;
                if (shift >= 64)
                {
                    return false;
                }
            }

            return false;
        }
    }
}


