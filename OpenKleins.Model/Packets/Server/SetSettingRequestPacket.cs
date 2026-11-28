using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Server
{
    [MessagePackObject]
    public sealed class SetSettingRequestPacket : Packet
    {
        public override string TypeId { get; set; } = "set_setting_request";

        [Key(2)]
        public SettingEntry[] Settings { get; set; } = System.Array.Empty<SettingEntry>();
    }
}

