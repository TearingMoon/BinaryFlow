using BinaryFlow;

namespace BinaryFlow.UnitTests.Models;

[BinarySerializable]
public sealed class DateTimeData
{
    public DateTime Value { get; init; }
}

[BinarySerializable]
public sealed class DateTimeOffsetData
{
    public DateTimeOffset Value { get; init; }
}

[BinarySerializable]
public sealed class TimeSpanData
{
    public TimeSpan Value { get; init; }
}

[BinarySerializable]
public sealed class GuidData
{
    public Guid Value { get; init; }
}

[BinarySerializable]
public sealed class HashSetData
{
    public HashSet<int?>? Values { get; init; }
}

[BinarySerializable]
public sealed class StringHashSetData
{
    public required HashSet<string> Values { get; init; }
}

[BinarySerializable]
public sealed class ExtendedCollectionData
{
    public required Dictionary<Guid, List<DateTimeOffset?>>
        Values { get; init; }
}