using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class RoleLevelUpResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "role_level_up_response";

        [Key(2)]
        public RoleSummary Role { get; set; } = new RoleSummary();

        [Key(3)]
        public StoreItemSummary[] Items { get; set; } = System.Array.Empty<StoreItemSummary>();
    }
}

