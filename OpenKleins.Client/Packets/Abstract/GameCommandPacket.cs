namespace OpenKleins.Client.Packets.Abstract
{
    /// <summary>
    /// 游戏命令号数据包
    /// </summary>
    public readonly struct GameCommandPacket
    {
        public GameCommandPacket(int command, int sequence, byte[]? body)
        {
            Command = command;
            Sequence = sequence;
            Body = body ?? Array.Empty<byte>();
        }

        public int Command { get; }

        public int Sequence { get; }

        public byte[] Body { get; }

        public static GameCommandPacket Empty(int command, int sequence)
        {
            return new GameCommandPacket(command, sequence, Array.Empty<byte>());
        }
    }
}
