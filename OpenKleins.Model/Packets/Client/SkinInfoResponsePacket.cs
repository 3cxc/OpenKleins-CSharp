using MessagePack;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Packets.Client
{
    /// <summary>
    /// 已拥有和正在使用的皮肤
    /// </summary>
    [MessagePackObject]
    public sealed class SkinInfoResponsePacket : Packet
    {
        [Key(0)]
        public SkinEntry[] Skins { get; set; } = System.Array.Empty<SkinEntry>();
    }
}
