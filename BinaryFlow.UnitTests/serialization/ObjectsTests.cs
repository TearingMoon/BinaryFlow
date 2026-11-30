using BinaryFlow;
using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

public sealed class ObjectTests
{
    [Fact]
    public void NestedObjects_RoundTrip_PreservesStructure()
    {
        var original = new NodeData
        {
            Name = "Root",
            Next = new NodeData
            {
                Name = "Child",
                Next = new NodeData
                {
                    Name = "Leaf"
                }
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<NodeData>(data);

        Assert.Equal("Root", restored.Name);

        var child = Assert.IsType<NodeData>(restored.Next);

        Assert.Equal("Child", child.Name);

        var leaf = Assert.IsType<NodeData>(child.Next);

        Assert.Equal("Leaf", leaf.Name);
        Assert.Null(leaf.Next);
    }

    [Fact]
    public void SharedReferences_AreSerializedIndependently()
    {
        var shared = new NodeData
        {
            Name = "Shared"
        };

        var original = new SharedReferenceData
        {
            First = shared,
            Second = shared
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<SharedReferenceData>(data);

        Assert.Equal("Shared", restored.First.Name);
        Assert.Equal("Shared", restored.Second.Name);

        Assert.NotSame(restored.First, restored.Second);
    }

    [Fact]
    public void NullableStruct_RoundTrip_PreservesValue()
    {
        var original = new StructData
        {
            Value = new VectorData
            {
                X = 10f,
                Y = 20f,
                Z = 30f
            }
        };

        byte[] data = BinarySerializer.Serialize(original);

        var restored =
            BinarySerializer.Deserialize<StructData>(data);

        Assert.Equal(original.Value, restored.Value);
    }

    [Fact]
    public void ParallelOperations_AreIndependent()
    {
        Parallel.For(0, 1000, index =>
        {
            var original = new NodeData
            {
                Name = $"Node {index}",
                Next = new NodeData
                {
                    Name = "Child"
                }
            };

            byte[] data = BinarySerializer.Serialize(original);

            var restored =
                BinarySerializer.Deserialize<NodeData>(data);

            Assert.Equal(original.Name, restored.Name);
            Assert.Equal("Child", restored.Next?.Name);
        });
    }
}