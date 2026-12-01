using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class RoleLevelUpResponsePacket : Packet
    {
        [Key(0)]
        public RoleSummary Role { get; set; } = new RoleSummary();

        [Key(1)]
        public StoreItemSummary[] Items { get; set; } = System.Array.Empty<StoreItemSummary>();
    }
}
