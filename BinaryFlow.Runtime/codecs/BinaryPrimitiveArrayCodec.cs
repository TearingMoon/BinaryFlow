using System;
using System.IO;

namespace BinaryFlow
{
    // Called by generated code in consumer assemblies.
    public static class BinaryPrimitiveArrayCodec
    {
        public static void WriteBytes(BinaryWriter writer, SerializationContext context,
            byte[]? values, bool allowsNull)
        {
            BinaryCollectionCodec.WriteLength(writer, context, values?.Length ?? -1, allowsNull);
            if (values != null && values.Length != 0)
                writer.Write(values);
        }

        public static byte[]? ReadBytes(BinaryReader reader, DeserializationContext context,
            bool allowsNull)
        {
            int length = BinaryCollectionCodec.ReadLength(reader, context, allowsNull);
            if (length == BinaryCollectionCodec.NullLength)
                return null;

            CheckRemaining(reader, length, 1);
            var values = new byte[length];
            int offset = 0;
            while (offset < length)
            {
                int read = reader.Read(values, offset, length - offset);
                if (read == 0)
                    throw new EndOfStreamException();
                offset += read;
            }
            return values;
        }

        public static void WriteInt32(BinaryWriter writer, SerializationContext context,
            int[]? values, bool allowsNull)
        {
            BinaryCollectionCodec.WriteLength(writer, context, values?.Length ?? -1, allowsNull);
            if (values == null || values.Length == 0)
                return;

            if (BitConverter.IsLittleEndian && writer.BaseStream is BoundedWriteStream stream)
                stream.WriteInt32Block(values);
            else
                foreach (int value in values)
                    writer.Write(value);
        }

        public static int[]? ReadInt32(BinaryReader reader, DeserializationContext context,
            bool allowsNull)
        {
            int length = BinaryCollectionCodec.ReadLength(reader, context, allowsNull);
            if (length == BinaryCollectionCodec.NullLength)
                return null;

            CheckRemaining(reader, length, sizeof(int));
            var values = new int[length];
            if (BitConverter.IsLittleEndian && reader is PayloadReader source)
                source.ReadInt32Block(values);
            else
                for (int i = 0; i < length; i++)
                    values[i] = reader.ReadInt32();
            return values;
        }

        private static void CheckRemaining(BinaryReader reader, int length, int elementSize)
        {
            var stream = reader.BaseStream;
            if (stream.CanSeek && length > (stream.Length - stream.Position) / elementSize)
                throw new EndOfStreamException("Incomplete array payload");
        }
    }
}
