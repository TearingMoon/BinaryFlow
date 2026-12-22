using BinaryFlow;
using BinaryFlow.Unity;
using UnityEngine;
using System.IO;

// The generated startup callback can be the only entry point into this assembly.
[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]
[assembly: BinaryFormatter(typeof(Vector2), typeof(Vector2Formatter))]
[assembly: BinaryFormatter(typeof(Vector3), typeof(Vector3Formatter))]
[assembly: BinaryFormatter(typeof(Vector4), typeof(Vector4Formatter))]
[assembly: BinaryFormatter(typeof(Quaternion), typeof(QuaternionFormatter))]
[assembly: BinaryFormatter(typeof(Color), typeof(ColorFormatter))]
[assembly: BinaryFormatter(typeof(Vector2Int), typeof(Vector2IntFormatter))]
[assembly: BinaryFormatter(typeof(Vector3Int), typeof(Vector3IntFormatter))]

namespace BinaryFlow.Unity
{
    public sealed class Vector2Formatter : IBinaryFormatter<Vector2>
    {
        public void Serialize(BinaryWriter writer, Vector2 value, SerializationContext context)
        {
            writer.Write(value.x);
            writer.Write(value.y);
        }

        public Vector2 Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Vector2(reader.ReadSingle(), reader.ReadSingle());
    }

    public sealed class Vector3Formatter : IBinaryFormatter<Vector3>
    {
        public void Serialize(BinaryWriter writer, Vector3 value, SerializationContext context)
        {
            writer.Write(value.x);
            writer.Write(value.y);
            writer.Write(value.z);
        }

        public Vector3 Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }

    public sealed class Vector4Formatter : IBinaryFormatter<Vector4>
    {
        public void Serialize(BinaryWriter writer, Vector4 value, SerializationContext context)
        {
            writer.Write(value.x);
            writer.Write(value.y);
            writer.Write(value.z);
            writer.Write(value.w);
        }

        public Vector4 Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Vector4(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }

    public sealed class QuaternionFormatter : IBinaryFormatter<Quaternion>
    {
        public void Serialize(BinaryWriter writer, Quaternion value, SerializationContext context)
        {
            writer.Write(value.x);
            writer.Write(value.y);
            writer.Write(value.z);
            writer.Write(value.w);
        }

        public Quaternion Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }

    public sealed class ColorFormatter : IBinaryFormatter<Color>
    {
        public void Serialize(BinaryWriter writer, Color value, SerializationContext context)
        {
            writer.Write(value.r);
            writer.Write(value.g);
            writer.Write(value.b);
            writer.Write(value.a);
        }

        public Color Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Color(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
    }

    public sealed class Vector2IntFormatter : IBinaryFormatter<Vector2Int>
    {
        public void Serialize(BinaryWriter writer, Vector2Int value, SerializationContext context)
        {
            writer.Write(value.x);
            writer.Write(value.y);
        }

        public Vector2Int Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Vector2Int(reader.ReadInt32(), reader.ReadInt32());
    }

    public sealed class Vector3IntFormatter : IBinaryFormatter<Vector3Int>
    {
        public void Serialize(BinaryWriter writer, Vector3Int value, SerializationContext context)
        {
            writer.Write(value.x);
            writer.Write(value.y);
            writer.Write(value.z);
        }

        public Vector3Int Deserialize(BinaryReader reader, DeserializationContext context) =>
            new Vector3Int(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
    }
}
