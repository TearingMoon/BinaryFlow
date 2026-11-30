using System;
using System.IO;
using System.Text;

namespace BinaryFlow
{
    public static class BinarySerializer
    {
        private static readonly Encoding Utf8 =
            new UTF8Encoding(false, true);

        public static byte[] Serialize<T>(
            T value,
            BinarySerializerOptions options = null)
        {
            options = options ?? BinarySerializerOptions.Default;

            var context = new SerializationContext(options);

            using (var stream =
                new BoundedWriteStream(options.MaxPayloadSize))
            using (var writer =
                new BinaryWriter(stream, Utf8, true))
            {
                context.WriteObject(writer, value);

                writer.Flush();

                return stream.ToArray();
            }
        }

        public static T Deserialize<T>(
            byte[] data,
            BinarySerializerOptions options = null)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            options = options ?? BinarySerializerOptions.Default;

            if (data.Length > options.MaxPayloadSize)
            {
                throw new InvalidDataException(
                    "Maximum payload size exceeded");
            }

            var context = new DeserializationContext(options);

            using (var stream = new MemoryStream(data, false))
            using (var reader = new BinaryReader(stream, Utf8, true))
            {
                T result = context.ReadObject<T>(reader);

                if (stream.Position != stream.Length)
                {
                    throw new InvalidDataException(
                        "Unexpected trailing data");
                }

                return result;
            }
        }
    }
}