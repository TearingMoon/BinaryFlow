using System;
using System.IO;
using System.Text;

namespace BinaryFlow
{
    // Keep the original buffer private. Exposing MemoryStream.GetBuffer would
    // also let custom formatters mutate the caller's payload.
    internal sealed class PayloadReader : BinaryReader
    {
        private readonly byte[] payload;

        internal PayloadReader(byte[] payload, Encoding encoding)
            : base(new MemoryStream(payload, false), encoding)
        {
            this.payload = payload;
        }

        internal void ReadInt32Block(int[] values)
        {
            int size = checked(values.Length * sizeof(int));
            int start = (int)BaseStream.Position;
            Buffer.BlockCopy(payload, start, values, 0, size);
            BaseStream.Position = start + size;
        }
    }
}
