using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 编队修改结果
    /// </summary>
    [MessagePackObject]
    public sealed class TeamOperationResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "team_operation_response";
    }
}

