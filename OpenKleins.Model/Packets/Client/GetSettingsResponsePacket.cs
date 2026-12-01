using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetSettingsResponsePacket : Packet
    {
        [Key(0)]
        public SettingEntry[] Settings { get; set; } = System.Array.Empty<SettingEntry>();
    }
}
