namespace OpenKleins.Client.Packets.Abstract
{
    /// <summary>
    /// 处理器负责的游戏命令号
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    internal sealed class GameCommandAttribute : Attribute
    {
        internal GameCommandAttribute(int command)
        {
            Command = command;
        }

        internal int Command { get; }
    }
}
