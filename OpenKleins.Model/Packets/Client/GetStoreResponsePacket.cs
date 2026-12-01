using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetStoreResponsePacket : Packet
    {
        [Key(0)]
        public StoreItemSummary[] Items { get; set; } = System.Array.Empty<StoreItemSummary>();
    }
}
