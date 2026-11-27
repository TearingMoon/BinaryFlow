using System.IO;

namespace BinaryFlow
{
    public interface IBinaryFormatter<T>
    {
        void Serialize(BinaryWriter writer, T value);

        T Deserialize(BinaryReader reader);
    }
}