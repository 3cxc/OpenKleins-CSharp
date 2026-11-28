using MessagePack;
using OpenKleins.Model.Packets.Abstract;

namespace OpenKleins.Model.Serialization
{
    public static class PacketSerializer
    {
        public static byte[] Serialize(Packet packet)
        {
            packet.Version = ProtocolInfo.ProtocolVersion;

#if DEBUG
            byte[] tmp = MessagePackSerializer.Serialize(packet, MessagePackResolver.Options);
            Console.WriteLine($"[PacketHandler] Serialize Packet(TypeId={packet.TypeId} Version={packet.Version})");
            Console.WriteLine($"[PacketHandler] Serialized data length: {tmp.Length} bytes \n");
            return tmp;
#else
            return MessagePackSerializer.Serialize(packet, MessagePackResolver.Options);
#endif
        }

        public static Packet Deserialize(byte[] data)
        {
#if DEBUG
            Packet packet = MessagePackSerializer.Deserialize<Packet>(data, MessagePackResolver.Options);
            Console.WriteLine($"[PacketHandler] Deserialize Packet(TypeId={packet.TypeId} Version={packet.Version})");
            Console.WriteLine($"[PacketHandler] Serialized data length: {data.Length} bytes \n");
            return packet;
#else
            return MessagePackSerializer.Deserialize<Packet>(data, MessagePackResolver.Options);
#endif
        }
    }
}