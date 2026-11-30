using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace BinaryFlow
{
    public sealed class SerializationContext : OperationContext
    {
        private static readonly Encoding Utf8 =
            new UTF8Encoding(false, true);

        private readonly HashSet<object> activeObjects =
            new HashSet<object>(ReferenceEqualityComparer.Instance);

        public SerializationContext(BinarySerializerOptions options)
            : base(options)
        {
        }

        public void WriteObject<T>(BinaryWriter writer, T value)
        {
            bool trackReference = !typeof(T).IsValueType;
            object reference = trackReference ? (object)value : null;

            if (trackReference && reference == null)
            {
                throw new InvalidDataException(
                    "Unexpected null object");
            }

            if (trackReference && reference.GetType() != typeof(T))
            {
                throw new InvalidDataException(
                    "Polymorphic serialization is not supported");
            }

            EnterObject();

            try
            {
                if (trackReference &&
                    !activeObjects.Add(reference))
                {
                    throw new InvalidDataException(
                        "Circular reference detected");
                }

                try
                {
                    FormatterRegistry<T>.Get()
                        .Serialize(writer, value, this);
                }
                finally
                {
                    if (trackReference)
                        activeObjects.Remove(reference);
                }
            }
            finally
            {
                ExitObject();
            }
        }

        public void WriteString(BinaryWriter writer, string value)
        {
            if (value == null)
            {
                throw new InvalidDataException(
                    "Unexpected null string");
            }

            int byteCount = Utf8.GetByteCount(value);

            ValidateStringLength(byteCount);

            writer.Write(value);
        }
    }
}