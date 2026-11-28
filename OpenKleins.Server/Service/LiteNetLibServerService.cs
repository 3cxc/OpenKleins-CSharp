using LiteNetLib;
using Microsoft.Extensions.Hosting;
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
    internal sealed class LiteNetLibServerService : IHostedService
    {
        private readonly NetworkManager network = new();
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

            network.PeerConnected += OnPeerConnected;
            network.PeerDisconnected += OnPeerDisconnected;
            network.DataReceived += OnDataReceived;
        }

        public bool IsListening => network.IsRunning;
        public Task StartAsync(CancellationToken cancellationToken)
        {
            int port = options.Port;
            IPAddress? ipv4 = null;
            IPAddress? ipv6 = null;

            if (!string.IsNullOrEmpty(options.BindAddress) && options.BindAddress != "0.0.0.0")
            {
                if (!IPAddress.TryParse(options.BindAddress, out var address))
                    throw new InvalidOperationException($"[Network] Invalid address: {options.BindAddress}");

                if (address.AddressFamily == AddressFamily.InterNetworkV6)
                    ipv6 = address;
                else
                    ipv4 = address;
            }

            Log.Print($"[Network] Listening on port {port}, max connections: {network.MaxConnections}.");
            if (!network.StartServer(port, ipv4, ipv6))
                throw new InvalidOperationException($"[Network] Invalid port: {port}");

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            network.Stop();
            return Task.CompletedTask;
        }

        public void PollEvents() => network.PollEvents();

        public void DisconnectPeer(int peerId) => network.DisconnectPeer(peerId);

        public void SendPacket(int peerId, Packet packet)
        {
            try
            {
                var data = PacketSerializer.Serialize(packet);
                network.SendToPeer(peerId, data);
            }
            catch (Exception ex)
            {
                Log.PrintErr($"[Network] Send Packet failed: {ex}");
            }
        }

        private string? ip = string.Empty;
        private int? port = 0;

        private void OnPeerConnected(int peerId)
        {
            NetPeer? peer = network.GetPeer(peerId);
            ip = peer?.Address?.ToString();
            port = peer?.Port;
            Log.Print($"[Network] Received a connection request from client {ip}:{port}.");

            status.PeerConnected();
        }

        private void OnPeerDisconnected(int peerId, DisconnectInfo info)
        {
            status.PeerDisconnected();
            Log.Print($"[Network] Client {ip}:{port} disconnected.\n");
        }

        private void OnDataReceived(int peerId, byte[] data)
        {
            try
            {
                var packet = PacketSerializer.Deserialize(data);
                registry.HandlePacket(packet, peerId);
            }
            catch (Exception ex)
            {
                Log.PrintErr($"[Network] Packet processing failed (PeerId={peerId}): {ex}");
                SendPacket(peerId, new ErrorPacket { Code = 500, Message = ex.Message });
            }
        }
    }

    internal class NetworkManager : INetEventListener
    {
        private readonly NetManager _netManager;
        private readonly Dictionary<int, NetPeer> _peers = new();
        private readonly int _maxConnections;

        public event Action<int>? PeerConnected;
        public event Action<int, DisconnectInfo>? PeerDisconnected;
        public event Action<int, byte[]>? DataReceived;

        public bool IsRunning { get; private set; }
        public int MaxConnections { get; }

        public NetworkManager(int maxConnections = 2048)
        {
            _maxConnections = maxConnections;
            MaxConnections = maxConnections;
            _netManager = new NetManager(this)
            {
                AutoRecycle = true,
                UnsyncedEvents = false,
                UnsyncedReceiveEvent = false,
                UnconnectedMessagesEnabled = false
            };
        }

        public bool StartServer(int port, IPAddress? ipv4 = null, IPAddress? ipv6 = null)
        {
            if (IsRunning) return false;

            try
            {
                if (ipv4 is not null)
                    _netManager.Start(ipv4, ipv6, port);
                else
                    _netManager.Start(port);
            }
            catch (Exception ex)
            {
                Log.PrintErr($"[Network] Failed to start network listener: ", ex);
                return false;
            }

            IsRunning = _netManager.IsRunning;
            if (!IsRunning)
            {
                return false;
            }

            return true;
        }

        public void Stop()
        {
            _netManager?.Stop();
            IsRunning = false;
            _peers.Clear();
        }

        public void PollEvents()
        {
            _netManager?.PollEvents();
        }

        public void SendToPeer(int peerId, byte[] data, DeliveryMethod method = DeliveryMethod.ReliableOrdered)
        {
            if (_peers.TryGetValue(peerId, out var peer))
                peer.Send(data, method);
        }

        public void DisconnectPeer(int peerId)
        {
            if (_peers.TryGetValue(peerId, out var peer))
                peer.Disconnect();
        }

        public NetPeer? GetPeer(int peerId) => _peers.GetValueOrDefault(peerId);

        void INetEventListener.OnConnectionRequest(ConnectionRequest request)
        {
            if (_peers.Count >= _maxConnections)
            {
                request.Reject();
                return;
            }
            request.Accept();
        }

        void INetEventListener.OnPeerConnected(NetPeer peer)
        {
            _peers[peer.Id] = peer;
            PeerConnected?.Invoke(peer.Id);
        }

        void INetEventListener.OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            _peers.Remove(peer.Id);
            PeerDisconnected?.Invoke(peer.Id, disconnectInfo);
        }

        void INetEventListener.OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            byte[] data = reader.GetRemainingBytes();
            DataReceived?.Invoke(peer.Id, data);
        }

        void INetEventListener.OnNetworkError(IPEndPoint endPoint, SocketError socketError) { }
        void INetEventListener.OnNetworkLatencyUpdate(NetPeer peer, int latency) { }
        void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType) { }
    }
}



