using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

public sealed class GuidTests
{
    [Fact]
    public void Guid_RoundTrip_PreservesValue()
    {
        var original = new GuidData
        {
            Value = Guid.NewGuid()
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<GuidData>(data);

        Assert.Equal(original.Value, restored.Value);
        Assert.Equal(16, data.Length);
    }

    [Fact]
    public void EmptyGuid_RoundTrip_PreservesValue()
    {
        var original = new GuidData
        {
            Value = Guid.Empty
        };

        byte[] data = BinarySerializer.Serialize(original);

        Assert.Equal(new byte[16], data);

        var restored =
            BinarySerializer.Deserialize<GuidData>(data);

        Assert.Equal(Guid.Empty, restored.Value);
    }

    [Fact]
    public void Guid_MatchesExpectedBinaryFormat()
    {
        var original = new GuidData
        {
            Value = Guid.Parse(
                "00112233-4455-6677-8899-aabbccddeeff")
        };

        byte[] expected =
        {
            0x33, 0x22, 0x11, 0x00,
            0x55, 0x44,
            0x77, 0x66,
            0x88, 0x99, 0xAA, 0xBB,
            0xCC, 0xDD, 0xEE, 0xFF
        };

        Assert.Equal(
            expected,
            BinarySerializer.Serialize(original));
    }

    [Fact]
    public void Guid_TruncatedPayload_ThrowsException()
    {
        byte[] data = new byte[15];

        Assert.Throws<EndOfStreamException>(() =>
        {
            BinarySerializer.Deserialize<GuidData>(data);
        });
    }
}