using System;
using System.IO;

namespace BinaryFlow
{
    public abstract class OperationContext
    {
        public BinarySerializerOptions Options { get; }

        public int Depth { get; private set; }

        public int ObjectCount { get; private set; }

        public long TotalCollectionElements { get; private set; }

        public long TotalStringBytes { get; private set; }

        protected OperationContext(BinarySerializerOptions options)
        {
            Options = options
                ?? throw new ArgumentNullException(nameof(options));
        }

        protected void EnterObject()
        {
            if (Depth >= Options.MaxDepth)
            {
                throw new InvalidDataException(
                    "Maximum object depth exceeded");
            }

            if (ObjectCount >= Options.MaxObjectCount)
            {
                throw new InvalidDataException(
                    "Maximum object count exceeded");
            }

            Depth++;
            ObjectCount++;
        }

        protected void ExitObject()
        {
            Depth--;
        }

        public void ValidateCollectionLength(int length)
        {
            if (length < 0 ||
                length > Options.MaxCollectionLength)
            {
                throw new InvalidDataException(
                    "Invalid collection length");
            }

            long cost = Math.Max(1, length);

            if (cost >
                Options.MaxTotalCollectionElements -
                TotalCollectionElements)
            {
                throw new InvalidDataException(
                    "Total collection budget exceeded");
            }

            TotalCollectionElements += cost;
        }

        public void ValidateStringLength(int byteCount)
        {
            if (byteCount < 0 ||
                byteCount > Options.MaxStringBytes)
            {
                throw new InvalidDataException(
                    "Invalid string length");
            }

            if (byteCount >
                Options.MaxTotalStringBytes - TotalStringBytes)
            {
                throw new InvalidDataException(
                    "Total string size exceeded");
            }

            TotalStringBytes += byteCount;
        }
    }
}