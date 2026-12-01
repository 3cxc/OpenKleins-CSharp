using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 更换皮肤的结果
    /// </summary>
    [MessagePackObject]
    public sealed class SetSkinResponsePacket : Packet
    {
        [Key(0)]
        public bool Success { get; set; }
    }
}
