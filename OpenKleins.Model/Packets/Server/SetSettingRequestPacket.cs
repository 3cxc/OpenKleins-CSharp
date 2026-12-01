using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class SetSettingRequestPacket : Packet
    {
        [Key(0)]
        public SettingEntry[] Settings { get; set; } = System.Array.Empty<SettingEntry>();
    }
}

