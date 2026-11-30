using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

public sealed class HashSetTests
{
    [Fact]
    public void HashSet_RoundTrip_PreservesElements()
    {
        var original = new HashSetData
        {
            Values = new HashSet<int?>
            {
                10, 20, 30, null
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<HashSetData>(data);

        Assert.NotNull(restored.Values);

        Assert.True(
            original.Values.SetEquals(restored.Values));
    }

    [Fact]
    public void HashSet_WhenEmpty_RemainsEmpty()
    {
        var original = new HashSetData
        {
            Values = new HashSet<int?>()
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<HashSetData>(data);

        Assert.NotNull(restored.Values);
        Assert.Empty(restored.Values);
    }

    [Fact]
    public void HashSet_WhenNull_RemainsNull()
    {
        var original = new HashSetData
        {
            Values = null
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<HashSetData>(data);

        Assert.Null(restored.Values);
    }

    [Fact]
    public void HashSet_CollectionLimitExceeded_ThrowsException()
    {
        var original = new HashSetData
        {
            Values = new HashSet<int?> { 1, 2, 3, 4 }
        };

        var options = new BinarySerializerOptions(
            maxCollectionLength: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(original, options);
        });

        byte[] data = BinarySerializer.Serialize(original);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<HashSetData>(
                data, options);
        });
    }

    [Fact]
    public void HashSet_DuplicateElement_ThrowsException()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write(2);

        writer.Write(true);
        writer.Write(10);

        writer.Write(true);
        writer.Write(10);

        writer.Flush();

        byte[] data = stream.ToArray();

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<HashSetData>(data);
        });
    }

    [Fact]
    public void HashSet_CustomComparer_ThrowsException()
    {
        var original = new StringHashSetData
        {
            Values = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                "David",
                "Alex"
            }
        };

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(original);
        });
    }

    [Fact]
    public void HashSet_DefaultStringComparer_Succeeds()
    {
        var original = new StringHashSetData
        {
            Values = new HashSet<string>
            {
                "David",
                "Alex"
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<StringHashSetData>(data);

        Assert.True(
            original.Values.SetEquals(restored.Values));
    }
}