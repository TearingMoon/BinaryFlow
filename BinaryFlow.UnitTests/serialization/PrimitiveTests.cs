using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

public sealed class PrimitiveTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    [InlineData(-25)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Integer_RoundTrip_PreservesValue(int value)
    {
        var original = new IntegerData
        {
            Value = value
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<IntegerData>(data);

        Assert.Equal(original.Value, restored.Value);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Boolean_RoundTrip_PreservesValue(bool value)
    {
        var original = new BooleanData
        {
            Value = value
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<BooleanData>(data);

        Assert.Equal(value, restored.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("David")]
    [InlineData("áéíóúñ")]
    [InlineData("日本語")]
    [InlineData("Robotics 🤖")]
    [InlineData("A\0B")]
    public void String_RoundTrip_PreservesValue(string? value)
    {
        var original = new StringData
        {
            Value = value
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<StringData>(data);

        Assert.Equal(value, restored.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(-100)]
    public void Primitives_RoundTrip_PreservesValues(int? nullableValue)
    {
        var original = new PrimitiveData
        {
            Integer = -250,
            Long = long.MaxValue,
            Float = 125.5f,
            Double = 12345.6789,
            Decimal = 12345.6789m,
            Boolean = true,
            Rank = TestRank.Elite,
            NullableInteger = nullableValue
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<PrimitiveData>(data);

        Assert.Equal(original.Integer, restored.Integer);
        Assert.Equal(original.Long, restored.Long);
        Assert.Equal(original.Float, restored.Float);
        Assert.Equal(original.Double, restored.Double);
        Assert.Equal(original.Decimal, restored.Decimal);
        Assert.Equal(original.Boolean, restored.Boolean);
        Assert.Equal(original.Rank, restored.Rank);
        Assert.Equal(original.NullableInteger, restored.NullableInteger);
    }
}