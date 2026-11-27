using System.IO;

namespace BinaryFlow
{
    public static class BinarySerializer
    {
        public static byte[] Serialize<T>(T value)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                FormatterRegistry<T>.Get().Serialize(writer, value);

                writer.Flush();

                return stream.ToArray();
            }
        }

        public static T Deserialize<T>(byte[] data)
        {
            using (var stream = new MemoryStream(data))
            using (var reader = new BinaryReader(stream))
            {
                return FormatterRegistry<T>.Get().Deserialize(reader);
            }
        }
    }
}