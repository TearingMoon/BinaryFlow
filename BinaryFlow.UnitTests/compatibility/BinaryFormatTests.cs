using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Compatibility;

public sealed class BinaryFormatTests
{
    [Fact]
    public void Serialize_Integer_MatchesExpectedFormat()
    {
        var original = new IntegerData
        {
            Value = 25
        };

        byte[] expected =
        {
            0x19, 0x00, 0x00, 0x00
        };

        byte[] actual =
            BinarySerializer.Serialize(original);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Deserialize_Integer_MatchesExpectedValue()
    {
        byte[] data =
        {
            0x19, 0x00, 0x00, 0x00
        };

        var restored =
            BinarySerializer.Deserialize<IntegerData>(data);

        Assert.Equal(25, restored.Value);
    }

    [Fact]
    public void Serialize_String_MatchesExpectedFormat()
    {
        var original = new StringData
        {
            Value = "David"
        };

        byte[] expected =
        {
            0x01,
            0x05,
            0x44, 0x61, 0x76, 0x69, 0x64
        };

        Assert.Equal(
            expected,
            BinarySerializer.Serialize(original));
    }

    [Fact]
    public void Serialize_NullString_MatchesExpectedFormat()
    {
        var original = new StringData
        {
            Value = null
        };

        byte[] expected = { 0x00 };

        Assert.Equal(
            expected,
            BinarySerializer.Serialize(original));
    }

    [Fact]
    public void Serialize_NullArray_MatchesExpectedFormat()
    {
        var original = new ArrayData
        {
            Values = null
        };

        byte[] expected =
        {
            0xFF, 0xFF, 0xFF, 0xFF
        };

        Assert.Equal(
            expected,
            BinarySerializer.Serialize(original));
    }

    [Fact]
    public void Serialize_EmptyArray_MatchesExpectedFormat()
    {
        var original = new ArrayData
        {
            Values = Array.Empty<int>()
        };

        byte[] expected =
        {
            0x00, 0x00, 0x00, 0x00
        };

        Assert.Equal(
            expected,
            BinarySerializer.Serialize(original));
    }

    [Fact]
    public void Serialize_Array_MatchesExpectedFormat()
    {
        var original = new ArrayData
        {
            Values = new[] { 10, 20 }
        };

        byte[] expected =
        {
            0x02, 0x00, 0x00, 0x00,
            0x0A, 0x00, 0x00, 0x00,
            0x14, 0x00, 0x00, 0x00
        };

        Assert.Equal(
            expected,
            BinarySerializer.Serialize(original));
    }
}