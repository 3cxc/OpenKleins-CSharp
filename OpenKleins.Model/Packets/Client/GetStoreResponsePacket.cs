using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetStoreResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_store_response";

        [Key(2)]
        public StoreItemSummary[] Items { get; set; } = System.Array.Empty<StoreItemSummary>();
    }
}

