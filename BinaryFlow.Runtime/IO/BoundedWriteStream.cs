using System;
using System.IO;

namespace BinaryFlow
{
    internal sealed class BoundedWriteStream : Stream
    {
        private readonly MemoryStream stream = new MemoryStream();
        private readonly long maxLength;

        public BoundedWriteStream(long maxLength)
        {
            if (maxLength <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxLength));

            this.maxLength = maxLength;
        }

        public override bool CanRead => false;

        public override bool CanSeek => false;

        public override bool CanWrite => true;

        public override long Length => stream.Length;

        public override long Position
        {
            get => stream.Position;
            set => throw new NotSupportedException();
        }

        public override void Write(
            byte[] buffer,
            int offset,
            int count)
        {
            ValidateWrite(count);

            stream.Write(buffer, offset, count);
        }

        public override void WriteByte(byte value)
        {
            ValidateWrite(1);

            stream.WriteByte(value);
        }

        internal void WriteInt32Block(int[] values)
        {
            if (values.Length > (maxLength - stream.Position) / sizeof(int))
                throw new InvalidDataException("Maximum payload size exceeded");

            int size = checked(values.Length * sizeof(int));
            int start = (int)stream.Position;
            stream.SetLength(start + size);
            Buffer.BlockCopy(values, 0, stream.GetBuffer(), start, size);
            stream.Position = start + size;
        }

        private void ValidateWrite(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            if (count > maxLength - stream.Position)
            {
                throw new InvalidDataException(
                    "Maximum payload size exceeded");
            }
        }

        public override void Flush()
        {
            stream.Flush();
        }

        public byte[] ToArray()
        {
            return stream.ToArray();
        }

        public override int Read(
            byte[] buffer,
            int offset,
            int count)
        {
            throw new NotSupportedException();
        }

        public override long Seek(
            long offset,
            SeekOrigin origin)
        {
            throw new NotSupportedException();
        }

        public override void SetLength(long value)
        {
            throw new NotSupportedException();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                stream.Dispose();

            base.Dispose(disposing);
        }
    }
}
