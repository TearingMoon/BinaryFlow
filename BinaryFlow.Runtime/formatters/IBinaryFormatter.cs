using System.IO;

namespace BinaryFlow
{
    public interface IBinaryFormatter<T>
    {
        void Serialize(
            BinaryWriter writer,
            T value,
            SerializationContext context);

        T Deserialize(
            BinaryReader reader,
            DeserializationContext context);
    }
}