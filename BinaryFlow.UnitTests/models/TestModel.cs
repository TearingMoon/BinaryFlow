using BinaryFlow;

namespace BinaryFlow.UnitTests.Models;

public enum TestRank : byte
{
    Rookie,
    Veteran,
    Elite
}

[BinarySerializable]
public sealed class IntegerData
{
    public int Value { get; init; }
}

[BinarySerializable]
public sealed class BooleanData
{
    public bool Value { get; init; }
}

[BinarySerializable]
public sealed class StringData
{
    public string? Value { get; init; }
}

[BinarySerializable]
public sealed class RequiredStringData
{
    public required string Value { get; init; }
}

[BinarySerializable]
public sealed class PrimitiveData
{
    public int Integer { get; init; }
    public long Long { get; init; }
    public float Float { get; init; }
    public double Double { get; init; }
    public decimal Decimal { get; init; }
    public bool Boolean { get; init; }
    public TestRank Rank { get; init; }
    public int? NullableInteger { get; init; }
}

[BinarySerializable]
public sealed class ArrayData
{
    public int[]? Values { get; init; }
}

[BinarySerializable]
public sealed class ListData
{
    public List<int?>? Values { get; init; }
}

[BinarySerializable]
public sealed class StringListData
{
    public required List<string> Values { get; init; }
}

[BinarySerializable]
public sealed class DictionaryData
{
    public required Dictionary<int, int> Values { get; init; }
}

[BinarySerializable]
public sealed class NestedCollectionData
{
    public required Dictionary<string, List<int?>> Values { get; init; }
}

[BinarySerializable]
public sealed class NodeData
{
    public required string Name { get; init; }

    public NodeData? Next { get; set; }
}

[BinarySerializable]
public sealed class SharedReferenceData
{
    public required NodeData First { get; init; }

    public required NodeData Second { get; init; }
}

[BinarySerializable]
public readonly struct VectorData
{
    public float X { get; init; }
    public float Y { get; init; }
    public float Z { get; init; }
}

[BinarySerializable]
public sealed class StructData
{
    public VectorData? Value { get; init; }
}