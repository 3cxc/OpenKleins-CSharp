namespace OpenKleins.Server.Model.DataStructures
{
    /// <summary>
    /// 每日签到状态
    /// </summary>
    public sealed class SignState
    {
        public int Month { get; set; }

        public int Day { get; set; }

        public int[] Days { get; set; } = Array.Empty<int>();
    }
}
