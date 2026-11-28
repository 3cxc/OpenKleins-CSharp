using OpenKleins.Client.Packets.Abstract;
using System.Reflection;

namespace OpenKleins.Client.Packets.Processor
{
    /// <summary>
    /// 客户端命令号分发器
    /// </summary>
    internal sealed class PacketHandler
    {
        private readonly Dictionary<int, ClientPacketProcessor> processors =
            new Dictionary<int, ClientPacketProcessor>();

        private PacketHandler(IEnumerable<ClientPacketProcessor> packetProcessors)
        {
            foreach (var processor in packetProcessors)
            {
                var attribute = processor.GetType().GetCustomAttribute<GameCommandAttribute>();
                if (attribute == null)
                {
                    throw new InvalidOperationException(
                        "client packet processor missing GameCommandAttribute: " + processor.GetType().Name);
                }

                if (processors.ContainsKey(attribute.Command))
                {
                    throw new InvalidOperationException(
                        "client packet processor already registered: " + attribute.Command);
                }

                processors.Add(attribute.Command, processor);
            }
        }

        internal static PacketHandler Discover(ClientPacketSession session)
        {
            var found = new List<ClientPacketProcessor>();
            foreach (var type in typeof(PacketHandler).Assembly.GetTypes())
            {
                if (type.IsAbstract || !typeof(ClientPacketProcessor).IsAssignableFrom(type))
                {
                    continue;
                }

                if (type.GetCustomAttribute<GameCommandAttribute>() == null)
                {
                    continue;
                }

                var processor = (ClientPacketProcessor?)Activator.CreateInstance(
                    type,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                    null,
                    new object[] { session },
                    null);

                if (processor != null)
                {
                    found.Add(processor);
                }
            }

            return new PacketHandler(found);
        }

        internal async Task<GameCommandPacket> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            if (!processors.TryGetValue(packet.Command, out var processor))
            {
                return GameCommandPacket.Empty(packet.Command + 1, packet.Sequence);
            }

            var body = await processor.HandleAsync(packet, token).ConfigureAwait(false);
            return new GameCommandPacket(packet.Command + 1, packet.Sequence, body);
        }
    }
}
