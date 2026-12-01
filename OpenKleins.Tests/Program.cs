using OpenKleins.Client.Serialization;
using OpenKleins.Model;
using OpenKleins.Model.DataStructures;
using OpenKleins.Model.Packets.Client;
using OpenKleins.Model.Serialization;

namespace OpenKleins.Tests
{
    internal static class Program
    {
        private static async Task<int> Main()
        {
            var failures = 0;
            failures += await Run("messagepack", TestMessagePack).ConfigureAwait(false);
            failures += await Run("proto-writer", TestProtoWriter).ConfigureAwait(false);

            Console.WriteLine(failures == 0 ? "all tests passed" : failures + " test(s) failed");
            return failures == 0 ? 0 : 1;
        }

        private static async Task<int> Run(string name, Func<Task> test)
        {
            try
            {
                await test().ConfigureAwait(false);
                Console.WriteLine("PASS " + name);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL " + name + " " + ex.Message);
                return 1;
            }
        }

        private static Task TestMessagePack()
        {
            var response = new LoginResponsePacket
            {
                Player = new PlayerProfile
                {
                    Id = 20210204,
                    Name = ProtocolInfo.ProjectName,
                    Level = 10,
                    Energy = 120,
                    Diamond = 1,
                    Gold = 2,
                    Copper = 3
                },
                ServerTime = 123456
            };

            var bytes = PacketSerializer.Serialize(response);
            var packet = PacketSerializer.Deserialize(bytes);
            Assert.Equal("LoginResponsePacket", packet.GetType().Name, "packet type");
            var back = (LoginResponsePacket)packet;
            Assert.Equal("OpenKleins", back.Player.Name, "player name");
            Assert.Equal(123456L, back.ServerTime, "server time");
            return Task.CompletedTask;
        }

        private static Task TestProtoWriter()
        {
            var writer = new ProtoWriter();
            writer.WriteVarint(1, 20210204);
            writer.WriteString(2, "OpenKleins");
            var body = writer.ToArray();
            var fields = ProtoReader.ReadFields(body);
            Assert.Equal(20210204UL, ProtoReader.GetVarint(fields, 1, 0), "varint field");
            Assert.Equal("OpenKleins", ProtoReader.GetString(fields, 2), "string field");
            return Task.CompletedTask;
        }
    }

    internal static class Assert
    {
        public static void Equal(int expected, int actual, string name)
        {
            if (expected != actual)
            {
                throw new InvalidOperationException(name + ", expected " + expected + " but got " + actual);
            }
        }

        public static void Equal(long expected, long actual, string name)
        {
            if (expected != actual)
            {
                throw new InvalidOperationException(name + ", expected " + expected + " but got " + actual);
            }
        }

        public static void Equal(ulong expected, ulong actual, string name)
        {
            if (expected != actual)
            {
                throw new InvalidOperationException(name + ", expected " + expected + " but got " + actual);
            }
        }

        public static void Equal(string expected, string actual, string name)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(name + ", expected " + expected + " but got " + actual);
            }
        }
    }
}
