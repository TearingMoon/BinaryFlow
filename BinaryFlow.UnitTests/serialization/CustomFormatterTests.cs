using System;
using System.Collections.Generic;
using System.IO;
using BinaryFlow;
using BinaryFlow.UnitTests.Serialization;
using Xunit;

[assembly: BinaryFormatter(typeof(TestVector3), typeof(TestVector3Formatter))]

namespace BinaryFlow.UnitTests.Serialization
{
    public readonly struct TestVector3 : IEquatable<TestVector3>
    {
        public float X { get; }

        public float Y { get; }

        public float Z { get; }

        public TestVector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public bool Equals(TestVector3 other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);
        }

        public override bool Equals(object? obj)
        {
            return obj is TestVector3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = X.GetHashCode();

                hash = (hash * 397) ^ Y.GetHashCode();
                hash = (hash * 397) ^ Z.GetHashCode();

                return hash;
            }
        }
    }

    public sealed class TestVector3Formatter : IBinaryFormatter<TestVector3>
    {
        public void Serialize(BinaryWriter writer, TestVector3 value, SerializationContext context)
        {
            writer.Write(value.X);
            writer.Write(value.Y);
            writer.Write(value.Z);
        }

        public TestVector3 Deserialize(BinaryReader reader, DeserializationContext context)
        {
            return new TestVector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }
    }

    [BinarySerializable]
    public sealed class CustomFormatterData
    {
        public TestVector3 Position { get; set; }
    }

    [BinarySerializable]
    public sealed class CustomFormatterArrayData
    {
        public TestVector3[] Values { get; set; } = Array.Empty<TestVector3>();
    }

    [BinarySerializable]
    public sealed class CustomFormatterListData
    {
        public List<TestVector3> Values { get; set; } = new List<TestVector3>();
    }

    [BinarySerializable]
    public sealed class CustomFormatterDictionaryData
    {
        public Dictionary<int, TestVector3> Values { get; set; } =
            new Dictionary<int, TestVector3>();
    }

    [BinarySerializable]
    public sealed class CustomFormatterHashSetData
    {
        public HashSet<TestVector3> Values { get; set; } = new HashSet<TestVector3>();
    }

    [BinarySerializable]
    public sealed class CustomFormatterNullableData
    {
        public TestVector3? Value { get; set; }
    }

    public sealed class CustomFormatterTests
    {
        [Fact]
        public void CustomFormatter_RoundTrip()
        {
            var original = new CustomFormatterData
            {
                Position = new TestVector3(10.5f, -20.25f, 30f),
            };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterData>(bytes);

            Assert.Equal(original.Position, result.Position);
        }

        [Fact]
        public void CustomFormatter_RootObject()
        {
            var original = new TestVector3(1f, 2f, 3f);

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<TestVector3>(bytes);

            Assert.Equal(original, result);
        }

        [Fact]
        public void CustomFormatter_Array()
        {
            var original = new CustomFormatterArrayData
            {
                Values = new[]
                {
                    new TestVector3(1f, 2f, 3f),
                    new TestVector3(4f, 5f, 6f),
                    new TestVector3(-1f, -2f, -3f),
                },
            };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterArrayData>(bytes);

            Assert.Equal(original.Values, result.Values);
        }

        [Fact]
        public void CustomFormatter_List()
        {
            var original = new CustomFormatterListData
            {
                Values = new List<TestVector3>
                {
                    new TestVector3(1f, 2f, 3f),
                    new TestVector3(4f, 5f, 6f),
                },
            };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterListData>(bytes);

            Assert.Equal(original.Values, result.Values);
        }

        [Fact]
        public void CustomFormatter_Dictionary()
        {
            var original = new CustomFormatterDictionaryData
            {
                Values = new Dictionary<int, TestVector3>
                {
                    { 1, new TestVector3(1f, 2f, 3f) },
                    { 2, new TestVector3(4f, 5f, 6f) },
                },
            };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterDictionaryData>(bytes);

            Assert.Equal(original.Values.Count, result.Values.Count);

            foreach (var pair in original.Values)
            {
                Assert.True(result.Values.TryGetValue(pair.Key, out var value));

                Assert.Equal(pair.Value, value);
            }
        }

        [Fact]
        public void CustomFormatter_HashSet()
        {
            var original = new CustomFormatterHashSetData
            {
                Values = new HashSet<TestVector3>
                {
                    new TestVector3(1f, 2f, 3f),
                    new TestVector3(4f, 5f, 6f),
                },
            };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterHashSetData>(bytes);

            Assert.True(original.Values.SetEquals(result.Values));
        }

        [Fact]
        public void CustomFormatter_Nullable()
        {
            var original = new CustomFormatterNullableData { Value = new TestVector3(1f, 2f, 3f) };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterNullableData>(bytes);

            var vector = Assert.IsType<TestVector3>(result.Value);

            Assert.Equal(new TestVector3(1f, 2f, 3f), vector);
        }

        [Fact]
        public void CustomFormatter_NullValue()
        {
            var original = new CustomFormatterNullableData { Value = null };

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterNullableData>(bytes);

            Assert.Null(result.Value);
        }

        [Fact]
        public void CustomFormatter_EmptyArray()
        {
            var original = new CustomFormatterArrayData();

            byte[] bytes = BinarySerializer.Serialize(original);

            var result = BinarySerializer.Deserialize<CustomFormatterArrayData>(bytes);

            Assert.Empty(result.Values);
        }

        [Fact]
        public void CustomFormatter_ExactBinaryRepresentation()
        {
            var original = new TestVector3(1f, 2f, 3f);

            byte[] bytes = BinarySerializer.Serialize(original);

            byte[] expected =
            {
                0x00,
                0x00,
                0x80,
                0x3F,
                0x00,
                0x00,
                0x00,
                0x40,
                0x00,
                0x00,
                0x40,
                0x40,
            };

            Assert.Equal(expected, bytes);
        }

        [Fact]
        public void CustomFormatter_TruncatedPayload()
        {
            var original = new TestVector3(1f, 2f, 3f);

            byte[] bytes = BinarySerializer.Serialize(original);

            Array.Resize(ref bytes, bytes.Length - 1);

            Assert.Throws<EndOfStreamException>(() =>
                BinarySerializer.Deserialize<TestVector3>(bytes)
            );
        }

        [Fact]
        public void CustomFormatter_AutomaticallyRegistered()
        {
            var formatter = FormatterRegistry<TestVector3>.Get();

            Assert.IsType<TestVector3Formatter>(formatter);
        }
    }
}
