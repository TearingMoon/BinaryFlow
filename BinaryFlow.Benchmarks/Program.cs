using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using BinaryFlow;
using MemoryPack;
using MessagePack;
using System.Text.Json;

bool quick = args is ["--quick"];
var output = quick ? "BenchmarkDotNet.Artifacts/quick" : "BenchmarkDotNet.Artifacts";
Directory.CreateDirectory(output);
using (var csv = File.CreateText(Path.Combine(output, "payload.csv")))
{
    csv.WriteLine("Codec,Count,Bytes");
    foreach (var codec in Enum.GetValues<Codec>())
    foreach (int count in new[] { 8, 1024 })
    {
        var test = new Comparison { Format = codec, Count = count };
        test.Setup();
        csv.WriteLine($"{codec},{count},{test.Serialize().Length}");
    }
}
using (var csv = File.CreateText(Path.Combine(output, "member-payload.csv")))
{
    csv.WriteLine("Model,Mode,Bytes");
    foreach (var model in Enum.GetValues<Shape>())
    foreach (var mode in Enum.GetValues<Access>())
    {
        var test = new MemberAccess { Model = model, Mode = mode };
        try
        {
            test.Setup();
            csv.WriteLine($"{model},{mode},{test.Serialize().Length}");
        }
        finally { test.Restore(); }
    }
}
using (var csv = File.CreateText(Path.Combine(output, "array-payload.csv")))
{
    csv.WriteLine("Count,ByteArrayBytes,Int32ArrayBytes");
    foreach (var count in PrimitiveArrays.Sizes)
    {
        var test = new PrimitiveArrays { Count = count };
        test.Setup();
        csv.WriteLine($"{count},{test.SerializeBytes().Length},{test.SerializeInt32().Length}");
    }
}
if (args is ["--validate"]) return;
if (quick)
    args = ["--filter", "PrimitiveArrays.*1024*", "--job", "Short", "--exporters", "json",
        "--artifacts", output];

BenchmarkSwitcher.FromAssembly(typeof(Comparison).Assembly).Run(args,
    DefaultConfig.Instance.AddColumn(StatisticColumn.OperationsPerSecond));

public enum Codec { BinaryFlow, Json, MessagePack, MemoryPack, Manual }

#nullable enable
[BinarySerializable, MessagePackObject, MemoryPackable]
public partial class Packet
{
    [Key(0)] public int Id { get; set; }
    [Key(1)] public string Name { get; set; } = "";
    [Key(2)] public int[] Samples { get; set; } = [];
}

#nullable restore
[MemoryDiagnoser]
public class Comparison
{
    [ParamsAllValues] public Codec Format { get; set; }
    [Params(8, 1024)] public int Count { get; set; }
    private Packet value;
    private byte[] bytes;

    [GlobalSetup]
    public void Setup()
    {
        value = new Packet { Id = 42, Name = "Málaga", Samples = Enumerable.Range(0, Count).ToArray() };
        bytes = Serialize();
        var copy = Deserialize();
        if (copy.Id != value.Id || copy.Name != value.Name || !copy.Samples.SequenceEqual(value.Samples))
            throw new InvalidDataException(Format.ToString());
    }

    [Benchmark]
    public byte[] Serialize() => Format switch
    {
        Codec.BinaryFlow => BinarySerializer.Serialize(value),
        Codec.Json => JsonSerializer.SerializeToUtf8Bytes(value),
        Codec.MessagePack => MessagePackSerializer.Serialize(value),
        Codec.MemoryPack => MemoryPackSerializer.Serialize(value),
        _ => Write(value)
    };

    [Benchmark]
    public Packet Deserialize() => Format switch
    {
        Codec.BinaryFlow => BinarySerializer.Deserialize<Packet>(bytes),
        Codec.Json => JsonSerializer.Deserialize<Packet>(bytes),
        Codec.MessagePack => MessagePackSerializer.Deserialize<Packet>(bytes),
        Codec.MemoryPack => MemoryPackSerializer.Deserialize<Packet>(bytes),
        _ => Read(bytes)
    };

    private static byte[] Write(Packet packet)
    {
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        writer.Write(packet.Id);
        writer.Write(packet.Name);
        writer.Write(packet.Samples.Length);
        foreach (var number in packet.Samples) writer.Write(number);
        return buffer.ToArray();
    }

    private static Packet Read(byte[] data)
    {
        using var reader = new BinaryReader(new MemoryStream(data));
        var packet = new Packet { Id = reader.ReadInt32(), Name = reader.ReadString(),
            Samples = new int[reader.ReadInt32()] };
        for (int i = 0; i < packet.Samples.Length; i++) packet.Samples[i] = reader.ReadInt32();
        return packet;
    }
}
