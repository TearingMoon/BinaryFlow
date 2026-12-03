using System.IO;
using BinaryFlow;

namespace BinaryFlow.Tests
{
    public sealed class Vector3Formatter : IBinaryFormatter<Vector3>
    {
        public void Serialize(BinaryWriter writer, Vector3 value, SerializationContext context)
        {
            writer.Write(value.X);
            writer.Write(value.Y);
            writer.Write(value.Z);
        }

        public Vector3 Deserialize(BinaryReader reader, DeserializationContext context)
        {
            return new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }
    }
}
