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
        public override string TypeId { get; set; } = "set_skin_request";

        [Key(2)]
        public uint RoleId { get; set; }

        [Key(3)]
        public uint SkinId { get; set; }
    }
}








