namespace OpenKleins.Server.Model.DataStructures.Player
{
    /// <summary>
    /// 玩家存档数据
    /// </summary>
    public sealed class PlayerState
    {
        public uint Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public uint Level { get; set; }
        public long Exp { get; set; }
        public int Energy { get; set; }
        public long Diamond { get; set; }
        public long Gold { get; set; }
        public long Copper { get; set; }
    }
}
