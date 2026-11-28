namespace OpenKleins.Client.Serialization
{
    internal sealed class ProtoWriter
    {
        private readonly MemoryStream stream = new MemoryStream();

        public void WriteVarint(int field, ulong value)
        {
            WriteKey(field, 0);
            WriteVarintValue(value);
        }

        public void WriteInt32(int field, int value)
        {
            WriteVarint(field, (ulong)(uint)value);
        }

        public void WriteBool(int field, bool value)
        {
            WriteVarint(field, value ? 1UL : 0UL);
        }

        public void WriteString(int field, string value)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(value ?? string.Empty);
            WriteKey(field, 2);
            WriteVarintValue((ulong)bytes.Length);
            stream.Write(bytes, 0, bytes.Length);
        }

        public void WriteMessage(int field, ProtoWriter message)
        {
            if (message == null)
            {
                return;
            }

            var bytes = message.ToArray();
            WriteKey(field, 2);
            WriteVarintValue((ulong)bytes.Length);
            stream.Write(bytes, 0, bytes.Length);
        }

        public byte[] ToArray()
        {
            return stream.ToArray();
        }

        private void WriteKey(int field, int wire)
        {
            WriteVarintValue(((ulong)field << 3) | (uint)wire);
        }

        private void WriteVarintValue(ulong value)
        {
            while (value >= 0x80)
            {
                stream.WriteByte((byte)((value & 0x7F) | 0x80));
                value >>= 7;
            }

            stream.WriteByte((byte)value);
        }
    }
}


