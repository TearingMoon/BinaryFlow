using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

public sealed class TemporalTests
{
    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void DateTime_RoundTrip_PreservesValueAndKind(
        DateTimeKind kind)
    {
        var original = new DateTimeData
        {
            Value = new DateTime(
                2026, 6, 15, 12, 30, 45, kind)
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<DateTimeData>(data);

        Assert.Equal(original.Value.Ticks, restored.Value.Ticks);
        Assert.Equal(original.Value.Kind, restored.Value.Kind);
        Assert.Equal(8, data.Length);
    }

    [Theory]
    [InlineData(-840)]
    [InlineData(-330)]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(345)]
    [InlineData(840)]
    public void DateTimeOffset_RoundTrip_PreservesOffset(
        int offsetMinutes)
    {
        var original = new DateTimeOffsetData
        {
            Value = new DateTimeOffset(
                2026, 11, 30, 12, 30, 45,
                TimeSpan.FromMinutes(offsetMinutes))
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<DateTimeOffsetData>(data);

        Assert.Equal(original.Value.Ticks, restored.Value.Ticks);
        Assert.Equal(original.Value.Offset, restored.Value.Offset);
        Assert.Equal(original.Value.UtcDateTime, restored.Value.UtcDateTime);
        Assert.Equal(10, data.Length);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(1L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue)]
    public void TimeSpan_RoundTrip_PreservesTicks(long ticks)
    {
        var original = new TimeSpanData
        {
            Value = new TimeSpan(ticks)
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<TimeSpanData>(data);

        Assert.Equal(original.Value, restored.Value);
        Assert.Equal(8, data.Length);
    }
}