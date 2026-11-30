using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

public sealed class CollectionTests
{
    [Fact]
    public void Array_RoundTrip_PreservesElements()
    {
        var original = new ArrayData
        {
            Values = new[] { 10, 20, -30, 40 }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<ArrayData>(data);

        Assert.Equal(original.Values, restored.Values);
    }

    [Fact]
    public void Array_WhenNull_RemainsNull()
    {
        var original = new ArrayData
        {
            Values = null
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<ArrayData>(data);

        Assert.Null(restored.Values);
    }

    [Fact]
    public void List_WithNullableElements_PreservesElements()
    {
        var original = new ListData
        {
            Values = new List<int?>
            {
                10, null, 20, null, 30
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<ListData>(data);

        Assert.Equal(original.Values, restored.Values);
    }

    [Fact]
    public void List_WhenEmpty_RemainsEmpty()
    {
        var original = new ListData
        {
            Values = new List<int?>()
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<ListData>(data);

        Assert.NotNull(restored.Values);
        Assert.Empty(restored.Values);
    }

    [Fact]
    public void List_WhenNull_RemainsNull()
    {
        var original = new ListData
        {
            Values = null
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<ListData>(data);

        Assert.Null(restored.Values);
    }

    [Fact]
    public void Dictionary_RoundTrip_PreservesEntries()
    {
        var original = new DictionaryData
        {
            Values = new Dictionary<int, int>
            {
                [1] = 100,
                [2] = 200,
                [3] = 300
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<DictionaryData>(data);

        Assert.Equal(original.Values.Count, restored.Values.Count);

        foreach (var pair in original.Values)
        {
            Assert.True(restored.Values.ContainsKey(pair.Key));
            Assert.Equal(pair.Value, restored.Values[pair.Key]);
        }
    }

    [Fact]
    public void NestedCollections_RoundTrip_PreservesStructure()
    {
        var original = new NestedCollectionData
        {
            Values = new Dictionary<string, List<int?>>
            {
                ["Alpha"] = new() { 1, null, 3 },
                ["Bravo"] = new() { 10, 20, 30 },
                ["Empty"] = new()
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<NestedCollectionData>(data);

        Assert.Equal(original.Values.Count, restored.Values.Count);

        foreach (var pair in original.Values)
        {
            Assert.True(restored.Values.ContainsKey(pair.Key));

            Assert.Equal(
                pair.Value,
                restored.Values[pair.Key]);
        }
    }

    [Fact]
    public void ExtendedNestedCollections_PreserveValues()
    {
        Guid id = Guid.NewGuid();

        var date = new DateTimeOffset(
            2026, 11, 30, 12, 0, 0,
            TimeSpan.FromHours(1));

        var original = new ExtendedCollectionData
        {
            Values = new Dictionary<Guid, List<DateTimeOffset?>>
            {
                [id] = new List<DateTimeOffset?>
                {
                    date,
                    null
                }
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<ExtendedCollectionData>(data);

        Assert.Single(restored.Values);

        var values = restored.Values[id];

        Assert.Equal(2, values.Count);
        Assert.True(values[0].HasValue);
        DateTimeOffset restoredDate =
        Assert.IsType<DateTimeOffset>(values[0]);

        Assert.Equal(date.Ticks, restoredDate.Ticks);
        Assert.Equal(date.Offset, restoredDate.Offset);
        Assert.Null(values[1]);
    }
}