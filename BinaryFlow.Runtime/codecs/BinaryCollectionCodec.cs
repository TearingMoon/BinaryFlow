using System.Collections.Generic;
using System.IO;

namespace BinaryFlow
{
    public static class BinaryCollectionCodec
    {
        public const int NullLength = -1;

        public static void WriteLength(
            BinaryWriter writer,
            SerializationContext context,
            int length,
            bool allowsNull
        )
        {
            if (length == NullLength)
            {
                if (!allowsNull)
                {
                    throw new InvalidDataException("Unexpected null collection");
                }

                writer.Write(NullLength);
                return;
            }

            context.ValidateCollectionLength(length);

            writer.Write(length);
        }

        public static int ReadLength(
            BinaryReader reader,
            DeserializationContext context,
            bool allowsNull
        )
        {
            int length = reader.ReadInt32();

            if (length == NullLength)
            {
                if (!allowsNull)
                {
                    throw new InvalidDataException("Unexpected null collection");
                }

                return NullLength;
            }

            context.ValidateCollectionLength(length);

            return length;
        }

        public static void ValidateComparer<T>(IEqualityComparer<T> comparer)
        {
            if (!ReferenceEquals(comparer, EqualityComparer<T>.Default))
            {
                throw new InvalidDataException("Custom collection comparers are not supported");
            }
        }
    }
}
