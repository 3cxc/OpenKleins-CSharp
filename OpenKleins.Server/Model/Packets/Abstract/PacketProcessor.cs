using OpenKleins.Model.Packets.Abstract;
using OpenKleins.Server.Service;

namespace OpenKleins.Server.Model.Packets.Abstract
{
    /// <summary>
    /// 数据包处理器基类
    /// </summary>
    /// <typeparam name="T">数据包类型</typeparam>
    internal abstract class PacketProcessor<T> where T : Packet
    {
        protected readonly LiteNetLibServerService Network;

        protected PacketProcessor(LiteNetLibServerService network)
        {
            Network = network;
        }

        public void Handle(Packet packet, int senderId)
        {
            Handle((T)packet, senderId);
        }

        protected abstract void Handle(T packet, int senderId);

        protected void Send(int peerId, Packet packet)
        {
            Network.SendPacket(peerId, packet);
        }

        public static Action<Packet, int> CreateHandler(PacketProcessor<T> instance)
        {
            return (packet, senderId) => instance.Handle((T)packet, senderId);
        }
    }
}
