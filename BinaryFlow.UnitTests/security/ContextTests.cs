using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Security;

public sealed class ContextTests
{
    [Fact]
    public void Serialize_CircularReference_ThrowsException()
    {
        var node = new NodeData
        {
            Name = "Root"
        };

        node.Next = node;

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(node);
        });
    }

    [Fact]
    public void Serialize_IndirectCircularReference_ThrowsException()
    {
        var first = new NodeData
        {
            Name = "First"
        };

        var second = new NodeData
        {
            Name = "Second",
            Next = first
        };

        first.Next = second;

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(first);
        });
    }

    [Fact]
    public void Serialize_MaxDepthExceeded_ThrowsException()
    {
        var data = CreateNodeChain(5);

        var options = new BinarySerializerOptions(
            maxDepth: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(data, options);
        });
    }

    [Fact]
    public void Deserialize_MaxDepthExceeded_ThrowsException()
    {
        var original = CreateNodeChain(5);

        byte[] data = BinarySerializer.Serialize(original);

        var options = new BinarySerializerOptions(
            maxDepth: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<NodeData>(data, options);
        });
    }

    [Fact]
    public void Serialization_MaxDepthReached_Succeeds()
    {
        var original = CreateNodeChain(3);

        var options = new BinarySerializerOptions(
            maxDepth: 3);

        byte[] data = BinarySerializer.Serialize(original, options);

        var restored =
            BinarySerializer.Deserialize<NodeData>(data, options);

        Assert.Equal("Node 0", restored.Name);
    }

    [Fact]
    public void Serialize_MaxObjectCountExceeded_ThrowsException()
    {
        var data = CreateNodeChain(5);

        var options = new BinarySerializerOptions(
            maxObjectCount: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(data, options);
        });
    }

    [Fact]
    public void Deserialize_MaxObjectCountExceeded_ThrowsException()
    {
        byte[] data =
            BinarySerializer.Serialize(CreateNodeChain(5));

        var options = new BinarySerializerOptions(
            maxObjectCount: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<NodeData>(data, options);
        });
    }

    [Fact]
    public void Serialize_MaxCollectionLengthExceeded_ThrowsException()
    {
        var original = new ListData
        {
            Values = new List<int?> { 1, 2, 3, 4 }
        };

        var options = new BinarySerializerOptions(
            maxCollectionLength: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(original, options);
        });
    }

    [Fact]
    public void Deserialize_MaxCollectionLengthExceeded_ThrowsException()
    {
        var original = new ListData
        {
            Values = new List<int?> { 1, 2, 3, 4 }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var options = new BinarySerializerOptions(
            maxCollectionLength: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<ListData>(data, options);
        });
    }

    [Fact]
    public void Deserialize_CumulativeCollectionBudgetExceeded_ThrowsException()
    {
        var original = new NestedCollectionData
        {
            Values = new Dictionary<string, List<int?>>
            {
                ["First"] = new() { 1, 2, 3 },
                ["Second"] = new() { 4, 5, 6 }
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var options = new BinarySerializerOptions(
            maxCollectionLength: 10,
            maxTotalCollectionElements: 6);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<NestedCollectionData>(
                data, options);
        });
    }

    [Fact]
    public void Serialize_MaxStringBytesExceeded_ThrowsException()
    {
        var original = new StringData
        {
            Value = "áéí"
        };

        var options = new BinarySerializerOptions(
            maxStringBytes: 5);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(original, options);
        });
    }

    [Fact]
    public void Deserialize_MaxStringBytesExceeded_ThrowsException()
    {
        var original = new StringData
        {
            Value = "áéí"
        };

        byte[] data = BinarySerializer.Serialize(original);

        var options = new BinarySerializerOptions(
            maxStringBytes: 5);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<StringData>(data, options);
        });
    }

    [Fact]
    public void Deserialize_CumulativeStringBudgetExceeded_ThrowsException()
    {
        var original = new StringListData
        {
            Values = new List<string>
            {
                "Hello",
                "World"
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var options = new BinarySerializerOptions(
            maxStringBytes: 10,
            maxTotalStringBytes: 8);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<StringListData>(
                data, options);
        });
    }

    [Fact]
    public void Serialize_MaxPayloadSizeExceeded_ThrowsException()
    {
        var original = new IntegerData
        {
            Value = 100
        };

        var options = new BinarySerializerOptions(
            maxPayloadSize: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Serialize(original, options);
        });
    }

    [Fact]
    public void Deserialize_MaxPayloadSizeExceeded_ThrowsException()
    {
        byte[] data = BinarySerializer.Serialize(
            new IntegerData { Value = 100 });

        var options = new BinarySerializerOptions(
            maxPayloadSize: 3);

        Assert.Throws<InvalidDataException>(() =>
        {
            BinarySerializer.Deserialize<IntegerData>(data, options);
        });
    }

    private static NodeData CreateNodeChain(int depth)
    {
        var root = new NodeData
        {
            Name = "Node 0"
        };

        var current = root;

        for (int i = 1; i < depth; i++)
        {
            var next = new NodeData
            {
                Name = $"Node {i}"
            };

            current.Next = next;
            current = next;
        }

        return root;
    }
}