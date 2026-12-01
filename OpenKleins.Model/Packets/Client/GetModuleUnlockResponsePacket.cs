using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetModuleUnlockResponsePacket : Packet
    {
        [Key(0)]
        public uint[] ModuleIds { get; set; } = System.Array.Empty<uint>();
    }
}
