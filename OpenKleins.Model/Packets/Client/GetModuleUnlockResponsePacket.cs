using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetModuleUnlockResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_module_unlock_response";

        [Key(2)]
        public uint[] ModuleIds { get; set; } = System.Array.Empty<uint>();
    }
}

