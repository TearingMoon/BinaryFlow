using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Security;

public sealed class InvalidPayloadTests
{
    [Fact]
    public void Deserialize_TruncatedInteger_ThrowsException()
    {
        byte[] data = { 0x01, 0x02 };

        Assert.Throws<EndOfStreamException>(() =>
        {
            BinarySerializer.Deserialize<IntegerData>(data);
        });
    }

    [Theory]
    [InlineData(2)]
    [InlineData(127)]
    [InlineData(255)]
    public void Deserialize_InvalidBoolean_ThrowsException(int value)
    {
        byte[] data = { (byte)value };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<BooleanData>(data);
        });
    }

    [Fact]
    public void Deserialize_UnexpectedTrailingBytes_ThrowsException()
    {
        byte[] data =
        {
            0x19, 0x00, 0x00, 0x00,
            0xFF
        };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<IntegerData>(data);
        });
    }

    [Fact]
    public void Deserialize_InvalidNegativeArrayLength_ThrowsException()
    {
        byte[] data =
        {
            0xFE, 0xFF, 0xFF, 0xFF
        };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<ArrayData>(data);
        });
    }

    [Fact]
    public void Deserialize_ExcessiveArrayLength_ThrowsException()
    {
        byte[] data =
        {
            0xFF, 0xFF, 0xFF, 0x7F
        };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<ArrayData>(data);
        });
    }

    [Fact]
    public void Deserialize_UnexpectedNullString_ThrowsException()
    {
        byte[] data = { 0x00 };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<RequiredStringData>(data);
        });
    }

    [Fact]
    public void Deserialize_TruncatedString_ThrowsException()
    {
        byte[] data =
        {
            0x01,
            0x05,
            0x41, 0x42
        };

        Assert.Throws<EndOfStreamException>(() =>
        {
            BinarySerializer.Deserialize<StringData>(data);
        });
    }

    [Fact]
    public void Deserialize_InvalidUtf8_ThrowsException()
    {
        byte[] data =
        {
            0x01,
            0x02,
            0xC0, 0xAF
        };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<StringData>(data);
        });
    }

    [Fact]
    public void Deserialize_InvalidStringLengthPrefix_ThrowsException()
    {
        byte[] data =
        {
            0x01,
            0xFF, 0xFF, 0xFF, 0xFF, 0x08
        };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<StringData>(data);
        });
    }

    [Fact]
    public void Deserialize_DuplicateDictionaryKey_ThrowsException()
    {
        byte[] data = CreateDuplicateKeyPayload();

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<DictionaryData>(data);
        });
    }

    private static byte[] CreateDuplicateKeyPayload()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write(2);

        writer.Write(1);
        writer.Write(100);

        writer.Write(1);
        writer.Write(200);

        writer.Flush();

        return stream.ToArray();
    }
}