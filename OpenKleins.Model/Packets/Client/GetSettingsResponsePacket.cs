using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    [MessagePackObject]
    public sealed class GetSettingsResponsePacket : Packet
    {
        public override string TypeId { get; set; } = "get_settings_response";

        [Key(2)]
        public SettingEntry[] Settings { get; set; } = System.Array.Empty<SettingEntry>();
    }
}

