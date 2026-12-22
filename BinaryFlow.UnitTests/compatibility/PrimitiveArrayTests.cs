using Xunit;

namespace BinaryFlow.UnitTests.Compatibility;

[BinarySerializable]
public class ArrayPair
{
    [BinaryMember(0)] public byte[] Bytes { get; set; } = [];
    [BinaryMember(1)] public int[] Numbers { get; set; } = [];
}

[BinarySerializable]
public class OptionalArrays
{
    public byte[]? Bytes { get; set; }
    public int[]? Numbers { get; set; }
}

public class PrimitiveArrayTests
{
    private static readonly byte[] Golden = Convert.FromHexString(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "compatibility", "arrays.hex")).Trim());

    private sealed class PartialStream(byte[] data) : MemoryStream(data)
    {
        public override bool CanSeek => false;
        public override int Read(byte[] buffer, int offset, int count) =>
            base.Read(buffer, offset, Math.Min(count, 1));
    }

    [Fact]
    public void ExternalStreamHandlesPartialReadsAndScalarInt32Fallback()
    {
        var formatter = FormatterRegistry<ArrayPair>.Get();
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        formatter.Serialize(writer, Sample(), new SerializationContext(BinarySerializerOptions.Default));
        Assert.Equal(Golden, buffer.ToArray());
        using var reader = new BinaryReader(new PartialStream(Golden));
        var copy = formatter.Deserialize(reader, new DeserializationContext(BinarySerializerOptions.Default));
        Assert.Equal(Sample().Bytes, copy.Bytes);
        Assert.Equal(Sample().Numbers, copy.Numbers);
        using var shortReader = new BinaryReader(new PartialStream(Golden[..6]));
        Assert.Throws<EndOfStreamException>(() => formatter.Deserialize(shortReader,
            new DeserializationContext(BinarySerializerOptions.Default)));
    }

    [Fact]
    public void RejectsHugeTruncatedArraysBeforeAllocating()
    {
        var options = new BinarySerializerOptions(maxCollectionLength: int.MaxValue,
            maxTotalCollectionElements: long.MaxValue);
        Assert.Throws<EndOfStreamException>(() =>
            BinarySerializer.Deserialize<ArrayPair>(Convert.FromHexString("00000000FFFFFF7F"), options));
    }

    private static ArrayPair Sample() => new()
    {
        Bytes = [0, 127, 128, 255],
        Numbers = [0, 1, -1, int.MinValue, int.MaxValue]
    };

    [Fact]
    public void PreservesCountAndLittleEndianValues()
    {
        Assert.Equal(Golden, BinarySerializer.Serialize(Sample()));
        var copy = BinarySerializer.Deserialize<ArrayPair>(Golden);
        Assert.Equal(Sample().Bytes, copy.Bytes);
        Assert.Equal(Sample().Numbers, copy.Numbers);
    }

    [Fact]
    public void NullAndEmptyHaveDistinctEncodings()
    {
        var absent = Convert.FromHexString("FFFFFFFFFFFFFFFF");
        Assert.Equal(absent, BinarySerializer.Serialize(new OptionalArrays()));
        var copy = BinarySerializer.Deserialize<OptionalArrays>(absent);
        Assert.Null(copy.Bytes);
        Assert.Null(copy.Numbers);
        Assert.Throws<InvalidDataException>(() => BinarySerializer.Deserialize<ArrayPair>(absent));
        Assert.Equal(new byte[8], BinarySerializer.Serialize(new ArrayPair()));
        var empty = BinarySerializer.Deserialize<ArrayPair>(new byte[8]);
        Assert.Empty(empty.Bytes);
        Assert.Empty(empty.Numbers);
    }

    [Fact]
    public void RejectsEveryTruncatedPrefix()
    {
        for (int i = 0; i < Golden.Length; i++)
            Assert.Throws<EndOfStreamException>(() => BinarySerializer.Deserialize<ArrayPair>(Golden[..i]));
    }

    [Theory]
    [InlineData("FEFFFFFF")]
    [InlineData("00000000FFFFFFFF")]
    [InlineData("00000000FFFFFF7F")]
    public void RejectsInvalidLengths(string hex) =>
        Assert.Throws<InvalidDataException>(() => BinarySerializer.Deserialize<ArrayPair>(Convert.FromHexString(hex)));

    [Fact]
    public void BudgetsCountElementsAndPayloadBytes()
    {
        var exact = new BinarySerializerOptions(maxPayloadSize: Golden.Length,
            maxCollectionLength: 5, maxTotalCollectionElements: 9);
        Assert.Equal(Golden, BinarySerializer.Serialize(Sample(), exact));
        Assert.Equal(Sample().Numbers, BinarySerializer.Deserialize<ArrayPair>(Golden, exact).Numbers);
        foreach (var limit in new[] {
            new BinarySerializerOptions(maxPayloadSize: Golden.Length - 1),
            new BinarySerializerOptions(maxTotalCollectionElements: 8),
            new BinarySerializerOptions(maxCollectionLength: 4) })
        {
            Assert.Throws<InvalidDataException>(() => BinarySerializer.Serialize(Sample(), limit));
            Assert.Throws<InvalidDataException>(() => BinarySerializer.Deserialize<ArrayPair>(Golden, limit));
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(1025)]
    [InlineData(100000)]
    public void MatchesScalarWriter(int count)
    {
        var model = new ArrayPair
        {
            Bytes = Enumerable.Range(0, count).Select(i => (byte)i).ToArray(),
            Numbers = Enumerable.Range(0, count).Select(i => ~i).ToArray()
        };
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        writer.Write(count);
        foreach (var b in model.Bytes) writer.Write(b);
        writer.Write(count);
        foreach (var i in model.Numbers) writer.Write(i);
        var bytes = buffer.ToArray();
        Assert.Equal(bytes, BinarySerializer.Serialize(model));
        var copy = BinarySerializer.Deserialize<ArrayPair>(bytes);
        Assert.Equal(model.Bytes, copy.Bytes);
        Assert.Equal(model.Numbers, copy.Numbers);
    }
}
