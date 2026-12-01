using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 更换皮肤的请求
    /// </summary>
    [MessagePackObject]
    public sealed class SetSkinRequestPacket : Packet
    {
        [Key(0)]
        public uint RoleId { get; set; }

        [Key(1)]
        public uint SkinId { get; set; }
    }
}
