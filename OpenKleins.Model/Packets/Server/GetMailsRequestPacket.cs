using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class GetMailsRequestPacket : Packet
    {
        [Key(0)]
        public uint Page { get; set; }

        [Key(1)]
        public uint MaxCount { get; set; }
    }
}
