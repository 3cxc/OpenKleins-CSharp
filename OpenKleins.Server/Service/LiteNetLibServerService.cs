using LiteNetLib;
using Microsoft.Extensions.Hosting;
using OpenKleins.Model;
using OpenKleins.Model.Packets.Abstract;
using OpenKleins.Model.Serialization;
using OpenKleins.Server.Model.Configuration.Launch;
using OpenKleins.Server.Model.Logging;
using System.Net;
using System.Net.Sockets;

namespace OpenKleins.Server.Service
{
    /// <summary>
    /// LiteNetLib 服务
    /// </summary>
    internal sealed class LiteNetLibServerService : IHostedService, INetEventListener
    {
        private readonly NetManager _netManager;
        private readonly ServerLaunchOptions options;
        private readonly PacketRegistryService registry;
        private readonly StatusService status;

        public LiteNetLibServerService(
            ServerLaunchOptions options,
            PacketRegistryService registry,
            StatusService status)
        {
            this.options = options;
            this.registry = registry;
            this.status = status;

            _netManager = new NetManager(this)
            {
                AutoRecycle = true,
                UnsyncedEvents = false,
                UnsyncedReceiveEvent = false,
                UnconnectedMessagesEnabled = false,
                IPv6Enabled = false
            };
        }

        public bool IsRunning => _netManager.IsRunning;
        public bool IsConnected => _netManager.FirstPeer?.ConnectionState == ConnectionState.Connected;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            if (IsRunning) return Task.CompletedTask;

            try
            {
                _netManager.Start(IPAddress.Parse("127.0.0.1"), IPAddress.IPv6Any, options.Port);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"[Network] Failed to start network listener", ex);
            }

            Log.Print($"[Network] Listening on port: {options.Port}.");

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _netManager.Stop();
            return Task.CompletedTask;
        }

        public void PollEvents() => _netManager.PollEvents();

        public void SendPacket(Packet packet)
        {
            try
            {
                var data = PacketSerializer.Serialize(packet);
                SendPacket(data);
            }
            catch (Exception ex)
            {
                Log.PrintErr($"[Network] Send Packet failed: {ex}");
            }
        }

        private void SendPacket(byte[] data, DeliveryMethod method = DeliveryMethod.ReliableOrdered)
        {
            _netManager?.FirstPeer?.Send(data, method);
        }

        void INetEventListener.OnConnectionRequest(ConnectionRequest request)
        {
            if (IsConnected)
            {
                request.Reject();
                return;
            }

            request.AcceptIfKey(ProtocolInfo.ProjectName);  
        }

        void INetEventListener.OnPeerConnected(NetPeer peer)
        {
            string ip = peer.Address.ToString();
            int port = peer.Port;
            Log.Print($"[Network] Received a connection request from client {ip}:{port}.");

            status.PeerConnected();
        }

        void INetEventListener.OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            string ip = peer.Address.ToString();
            int port = peer.Port;
            
            status.PeerDisconnected();
            Log.Print($"[Network] Client {ip}:{port} disconnected. Reason: {disconnectInfo.Reason.ToString()}.\n");
        }

        void INetEventListener.OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            byte[] data = reader.GetRemainingBytes();
            try
            {
                var packet = PacketSerializer.Deserialize(data);
                registry.HandlePacket(packet);
            }
            catch (Exception ex)
            {
                Log.PrintErr($"[Network] Packet processing failed: {ex}");

                try
                {
                    var dataBytes = PacketSerializer.Serialize(new ErrorPacket { Code = 500, Message = ex.Message });
                    if (dataBytes.Length <= peer.Mtu - 8)
                        peer.Disconnect(dataBytes);
                    else
                        peer.Disconnect();
                }
                catch (Exception)
                {
                    peer.Disconnect();
                }               
            }
        }

        void INetEventListener.OnNetworkError(IPEndPoint endPoint, SocketError socketError) { }
        void INetEventListener.OnNetworkLatencyUpdate(NetPeer peer, int latency) { }
        void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType) { }
    }
}



