using OpenKleins.Model.Packets.Abstract;
using System.Collections.Concurrent;

namespace OpenKleins.Model.Packets.Processor
{
    public class PacketHandler
    {
        // 数据包与其处理委托的映射
        private readonly ConcurrentDictionary<Type, Action<Packet, int>> handlers = new ConcurrentDictionary<Type, Action<Packet, int>>();

        /// <summary>
        /// 注册某个数据包的处理器
        /// </summary>
        /// <typeparam name="T">数据包</typeparam>
        /// <param name="handler">处理器函数</param>
        public void Register<T>(Action<T, int> handler) where T : Packet
        {
            Type type = typeof(T);
            if (!handlers.TryAdd(type, (packet, peerId) => handler((T)packet, peerId)))
            {
                throw new InvalidOperationException($"Packet handler for {type.Name} already registered.");
            }
        }

        /// <summary>
        /// 移除某个数据包的处理器
        /// </summary>
        public void Unregister<T>() where T : Packet
        {
            handlers.TryRemove(typeof(T), out _);
        }

        /// <summary>
        /// 接收一个数据包，并根据其类型分发给已注册的处理器
        /// </summary>
        /// <param name="packet">接收到的数据包</param>
        /// <param name="peerId">发送方的 peer ID</param>
        public void HandlePacket(Packet packet, int peerId)
        {
            Type type = packet.GetType();
            if (handlers.TryGetValue(type, out var handler))
            {
                try
                {
                    handler(packet, peerId);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Packet handler for {type.Name} failed with PeerId={peerId}", ex);
                }
            }
            else
            {
                Console.Error.WriteLine($"No handler registered for packet type: {type.Name}");
            }
        }

        public int GetPacketHandlers()
        {
            return handlers.Count;
        }

        // 清空所有处理器
        public void Clear()
        {
            handlers.Clear();
        }
    }
}

