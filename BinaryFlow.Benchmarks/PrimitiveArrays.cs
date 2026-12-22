#nullable enable
using BenchmarkDotNet.Attributes;
using BinaryFlow;

[BinarySerializable]
public class BytesPacket
{
    public byte[] Values { get; set; } = [];
}

[BinarySerializable]
public class IntegersPacket
{
    public int[] Values { get; set; } = [];
}

[MemoryDiagnoser]
public class PrimitiveArrays
{
    public static int[] Sizes => [8, 1024, 16384];

    [ParamsSource(nameof(Sizes))]
    public int Count { get; set; }

    private BytesPacket bytes = null!;
    private IntegersPacket integers = null!;
    private byte[] bytePayload = null!;
    private byte[] intPayload = null!;

    [GlobalSetup]
    public void Setup()
    {
        bytes = new BytesPacket { Values = Enumerable.Range(0, Count).Select(i => (byte)i).ToArray() };
        integers = new IntegersPacket { Values = Enumerable.Range(0, Count).Select(i => ~i).ToArray() };
        bytePayload = SerializeBytes();
        intPayload = SerializeInt32();
        if (bytePayload.Length != Count + 4 || intPayload.Length != 4 * Count + 4 ||
            !bytes.Values.SequenceEqual(DeserializeBytes().Values) ||
            !integers.Values.SequenceEqual(DeserializeInt32().Values))
            throw new InvalidDataException("Primitive array round trip failed");
    }

    [Benchmark] public byte[] SerializeBytes() => BinarySerializer.Serialize(bytes);
    [Benchmark] public BytesPacket DeserializeBytes() => BinarySerializer.Deserialize<BytesPacket>(bytePayload);
    [Benchmark] public byte[] SerializeInt32() => BinarySerializer.Serialize(integers);
    [Benchmark] public IntegersPacket DeserializeInt32() => BinarySerializer.Deserialize<IntegersPacket>(intPayload);
}
