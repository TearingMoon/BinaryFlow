#nullable enable
using System.Reflection;
using BinaryFlow;

// Benchmark-only adapter for the non-null leaf models in Models.cs and Packet.
// The runtime, object tracking and wire codecs are identical across variants.
internal sealed class ReflectionFormatter<T>(bool cache) : IBinaryFormatter<T> where T : new()
{
    private readonly PropertyInfo[]? properties = cache ? Discover() : null;

    // These fixtures have only public properties in declaration order (.NET 10).
    private static PropertyInfo[] Discover() =>
        typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);

    public void Serialize(BinaryWriter writer, T value, SerializationContext context)
    {
        object instance = value!;
        foreach (var member in properties ?? Discover())
        {
            var field = member.GetValue(instance);
            if (member.PropertyType == typeof(int))
                writer.Write((int)field!);
            else if (member.PropertyType == typeof(string))
                BinaryValueCodec.WriteString(writer, context, (string?)field, false);
            else if (member.PropertyType == typeof(int[]))
                BinaryPrimitiveArrayCodec.WriteInt32(writer, context, (int[])field!, false);
            else throw new NotSupportedException(member.Name);
        }
    }

    public T Deserialize(BinaryReader reader, DeserializationContext context)
    {
        // Keep one box for struct setters and unbox only after all assignments.
        object instance = new T()!;
        foreach (var member in properties ?? Discover())
        {
            object field;
            if (member.PropertyType == typeof(int))
                field = reader.ReadInt32();
            else if (member.PropertyType == typeof(string))
                field = BinaryValueCodec.ReadRequiredString(reader, context);
            else if (member.PropertyType == typeof(int[]))
                field = BinaryPrimitiveArrayCodec.ReadInt32(reader, context, false)!;
            else throw new NotSupportedException(member.Name);
            member.SetValue(instance, field);
        }
        return (T)instance;
    }
}
