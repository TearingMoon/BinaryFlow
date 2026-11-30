using System;
using System.IO;

namespace BinaryFlow
{
    public static class BinaryValueCodec
    {
        public static void WriteDateTime(
            BinaryWriter writer,
            DateTime value)
        {
            writer.Write(value.ToBinary());
        }

        public static DateTime ReadDateTime(BinaryReader reader)
        {
            long value = reader.ReadInt64();

            try
            {
                return DateTime.FromBinary(value);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidDataException(
                    "Invalid DateTime value", exception);
            }
        }

        public static void WriteDateTimeOffset(
            BinaryWriter writer,
            DateTimeOffset value)
        {
            writer.Write(value.Ticks);

            short offsetMinutes = (short)(
                value.Offset.Ticks / TimeSpan.TicksPerMinute);

            writer.Write(offsetMinutes);
        }

        public static DateTimeOffset ReadDateTimeOffset(
            BinaryReader reader)
        {
            long ticks = reader.ReadInt64();
            short offsetMinutes = reader.ReadInt16();

            if (offsetMinutes < -840 || offsetMinutes > 840)
            {
                throw new InvalidDataException(
                    "Invalid DateTimeOffset offset");
            }

            try
            {
                var offset = TimeSpan.FromTicks(
                    (long)offsetMinutes * TimeSpan.TicksPerMinute);

                return new DateTimeOffset(ticks, offset);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidDataException(
                    "Invalid DateTimeOffset value", exception);
            }
        }

        public static void WriteGuid(
            BinaryWriter writer,
            Guid value)
        {
            writer.Write(value.ToByteArray());
        }

        public static Guid ReadGuid(BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes(16);

            if (bytes.Length != 16)
            {
                throw new EndOfStreamException(
                    "Incomplete Guid payload");
            }

            return new Guid(bytes);
        }
    }
}