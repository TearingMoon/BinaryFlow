using System.IO;
using System.Text;

namespace BinaryFlow
{
    public sealed class DeserializationContext : OperationContext
    {
        private static readonly Encoding Utf8 =
            new UTF8Encoding(false, true);

        public DeserializationContext(BinarySerializerOptions options)
            : base(options)
        {
        }

        public T ReadObject<T>(BinaryReader reader)
        {
            EnterObject();

            try
            {
                return FormatterRegistry<T>.Get()
                    .Deserialize(reader, this);
            }
            finally
            {
                ExitObject();
            }
        }

        public bool ReadBoolean(BinaryReader reader)
        {
            byte value = reader.ReadByte();

            if (value > 1)
            {
                throw new InvalidDataException(
                    "Invalid boolean value");
            }

            return value == 1;
        }

        public string ReadString(BinaryReader reader)
        {
            int byteCount = ReadStringByteCount(reader);

            ValidateStringLength(byteCount);

            if (reader.BaseStream.CanSeek)
            {
                long remaining = reader.BaseStream.Length -
                                 reader.BaseStream.Position;

                if (byteCount > remaining)
                {
                    throw new EndOfStreamException(
                        "Incomplete string payload");
                }
            }

            byte[] bytes = reader.ReadBytes(byteCount);

            if (bytes.Length != byteCount)
            {
                throw new EndOfStreamException(
                    "Incomplete string payload");
            }

            try
            {
                return Utf8.GetString(bytes);
            }
            catch (DecoderFallbackException exception)
            {
                throw new InvalidDataException(
                    "Invalid UTF-8 string", exception);
            }
        }

        private static int ReadStringByteCount(BinaryReader reader)
        {
            uint result = 0;

            for (int shift = 0; shift <= 28; shift += 7)
            {
                byte current = reader.ReadByte();

                if (shift == 28 && (current & 0xF8) != 0)
                {
                    throw new InvalidDataException(
                        "Invalid string length prefix");
                }

                result |= (uint)(current & 0x7F) << shift;

                if ((current & 0x80) == 0)
                {
                    return (int)result;
                }
            }

            throw new InvalidDataException(
                "Invalid string length prefix");
        }
    }
}