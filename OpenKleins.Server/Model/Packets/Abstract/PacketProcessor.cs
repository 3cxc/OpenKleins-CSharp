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

        protected abstract void Handle(T packet);

        protected void Send(Packet packet)
        {
            Network.SendPacket(packet);
        }

        public static Action<Packet> CreateHandler(PacketProcessor<T> instance)
        {
            return (packet) => instance.Handle((T)packet);
        }
    }
}
