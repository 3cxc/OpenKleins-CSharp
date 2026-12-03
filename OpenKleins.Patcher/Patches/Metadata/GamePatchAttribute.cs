namespace OpenKleins.Patcher.Patches.Metadata
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    internal sealed class GamePatchAttribute : Attribute
    {
        /// <summary>
        /// 补丁名称
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// 注册优先级
        /// </summary>
        public int Order { get; }

        /// <summary>
        /// 失败时是否终止游戏
        /// </summary>
        public bool Critical { get; set; }

        public GamePatchAttribute(string name, int order = 0) { Name = name; Order = order; }
    }
}
