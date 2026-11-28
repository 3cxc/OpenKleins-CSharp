using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    /// <summary>
    /// 拉取角色列表的请求
    /// </summary>
    [MessagePackObject]
    public sealed class GetRolesRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "get_roles_request";

    }
}








