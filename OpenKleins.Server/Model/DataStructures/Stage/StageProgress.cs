
namespace OpenKleins.Server.Model.DataStructures.Stage
{
    /// <summary>
    /// 关卡通关记录
    /// </summary>
    public sealed class StageProgress
    {
        public int Type { get; set; }
        public int Chapter { get; set; }
        public int Main { get; set; }
        public int Minor { get; set; }
        public int Score { get; set; }
    }
}







