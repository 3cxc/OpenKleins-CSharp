using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理登录请求，把游戏登录包转发到服务端，并生成 CSLoginRes
    /// </summary>
    [GameCommand(1001)]
    internal sealed class LoginPacketProcessor : ClientPacketProcessor
    {
        internal LoginPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var login = new LoginRequestPacket
            {
                UserId = ProtoReader.GetString(fields, 1),
                Account = ProtoReader.GetString(fields, 20),
                Device = ProtoReader.GetString(fields, 18),
                ClientVersion = ProtoReader.GetString(fields, 10)
            };

            var result = await Session.RequestAsync<LoginResponsePacket>(login, token).ConfigureAwait(false);
            return LoginResponseMapper.Build(result);
        }
    }
}
