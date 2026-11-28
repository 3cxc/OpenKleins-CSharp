using MessagePack;
using MessagePack.Resolvers;

namespace OpenKleins.Model.Serialization
{
    public static class MessagePackResolver
    {
        private static bool _initialized;
        private static readonly object _lock = new object();

        public static MessagePackSerializerOptions Options { get; private set; } = null!;

        static MessagePackResolver()
        {
            lock (_lock)
            {
                if (_initialized)
                {
                    return;
                }

                IFormatterResolver combinedResolver = CompositeResolver.Create(
                    MessagePackGeneratedResolver.Instance,
                    BuiltinResolver.Instance
                );

                Options = new MessagePackSerializerOptions(combinedResolver)
                    .WithCompression(MessagePackCompression.Lz4BlockArray);

                _initialized = true;
            }
        }
    }

    [GeneratedMessagePackResolver]
    public partial class MessagePackGeneratedResolver
    {
    }
}
