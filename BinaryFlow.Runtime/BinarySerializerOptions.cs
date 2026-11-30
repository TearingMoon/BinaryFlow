using System;

namespace BinaryFlow
{
    public sealed class BinarySerializerOptions
    {
        public static BinarySerializerOptions Default { get; } =
            new BinarySerializerOptions();

        public int MaxDepth { get; }

        public int MaxObjectCount { get; }

        public int MaxCollectionLength { get; }

        public long MaxTotalCollectionElements { get; }

        public int MaxStringBytes { get; }

        public long MaxTotalStringBytes { get; }

        public int MaxPayloadSize { get; }

        public BinarySerializerOptions(
            int maxDepth = 64,
            int maxObjectCount = 100000,
            int maxCollectionLength = 100000,
            long maxTotalCollectionElements = 1000000,
            int maxStringBytes = 65536,
            long maxTotalStringBytes = 16 * 1024 * 1024,
            int maxPayloadSize = 64 * 1024 * 1024)
        {
            if (maxDepth <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxDepth));

            if (maxObjectCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxObjectCount));

            if (maxCollectionLength <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxCollectionLength));

            if (maxTotalCollectionElements <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(maxTotalCollectionElements));

            if (maxStringBytes <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxStringBytes));

            if (maxTotalStringBytes <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxTotalStringBytes));

            if (maxPayloadSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxPayloadSize));

            MaxDepth = maxDepth;
            MaxObjectCount = maxObjectCount;
            MaxCollectionLength = maxCollectionLength;
            MaxTotalCollectionElements = maxTotalCollectionElements;
            MaxStringBytes = maxStringBytes;
            MaxTotalStringBytes = maxTotalStringBytes;
            MaxPayloadSize = maxPayloadSize;
        }
    }
}