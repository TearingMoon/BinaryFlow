#nullable enable
using BenchmarkDotNet.Attributes;
using BinaryFlow;
using System.Text.Json;

public enum Access { Generated, CachedReflection, ReflectionPerObject }
public enum Shape
{
    Packet8, Packet1024, Wide50, Wide100, Nested, Objects1000, Structs1000,
    Ascii16, Ascii4096, Unicode16, Unicode4096
}

[MemoryDiagnoser]
public class MemberAccess
{
    [ParamsAllValues] public Shape Model { get; set; }
    [ParamsAllValues] public Access Mode { get; set; }
    private Func<byte[]> write = null!;
    private Func<object> read = null!;

    [GlobalSetup]
    public void Setup()
    {
        Restore();
        switch (Model)
        {
            case Shape.Packet8: Prepare(PacketOf(8)); break;
            case Shape.Packet1024: Prepare(PacketOf(1024)); break;
            case Shape.Wide50: Prepare(Wide<Wide50>()); break;
            case Shape.Wide100: Prepare(Wide<Wide100>()); break;
            case Shape.Nested:
                Prepare(new Envelope { Content = PacketOf(8), Details = new Item { Id = 7, Quantity = 99 } });
                break;
            case Shape.Objects1000:
                Prepare(new ObjectBatch { Items = Enumerable.Range(1, 1000)
                    .Select(i => new Item { Id = i, Quantity = -i }).ToList() });
                break;
            case Shape.Structs1000:
                Prepare(new PointBatch { Points = Enumerable.Range(1, 1000)
                    .Select(i => new Point { X = i, Y = -i }).ToList() });
                break;
            case Shape.Ascii16: Prepare(new TextPacket { Text = new string('A', 16) }); break;
            case Shape.Ascii4096: Prepare(new TextPacket { Text = new string('A', 4096) }); break;
            case Shape.Unicode16: Prepare(new TextPacket { Text = new string('界', 16) }); break;
            case Shape.Unicode4096: Prepare(new TextPacket { Text = new string('界', 4096) }); break;
            default: throw new ArgumentOutOfRangeException();
        }
    }

    private static Packet PacketOf(int count) =>
        new() { Id = 42, Name = "Málaga", Samples = Enumerable.Range(0, count).ToArray() };

    private static T Wide<T>() where T : class, new()
    {
        var value = new T();
        int i = 0;
        foreach (var member in typeof(T).GetProperties()) member.SetValue(value, ++i);
        return value;
    }

    private void Prepare<T>(T value) where T : class
    {
        var bytes = BinarySerializer.Serialize(value);
        Configure(Mode);
        write = () => BinarySerializer.Serialize(value);
        read = () => BinarySerializer.Deserialize<T>(bytes);
        if (!bytes.SequenceEqual(write()) || JsonSerializer.Serialize(value) != JsonSerializer.Serialize((T)read()))
            throw new InvalidDataException($"{Model} / {Mode} failed wire or value validation");
    }

    // Only leaf formatters change. Containers always use the generated traversal.
    private static void Configure(Access mode)
    {
        Select<Packet>(mode);
        Select<Item>(mode);
        Select<Point>(mode);
        Select<TextPacket>(mode);
        Select<Wide50>(mode);
        Select<Wide100>(mode);
    }

    private static class Original<T>
    {
        internal static readonly IBinaryFormatter<T> Formatter = FormatterRegistry<T>.Get();
    }

    private static void Select<T>(Access mode) where T : new() =>
        FormatterRegistry<T>.Register(mode == Access.Generated
            ? Original<T>.Formatter : new ReflectionFormatter<T>(mode == Access.CachedReflection));

    [GlobalCleanup]
    public void Restore() => Configure(Access.Generated);

    [Benchmark] public byte[] Serialize() => write();
    [Benchmark] public object Deserialize() => read();
}
