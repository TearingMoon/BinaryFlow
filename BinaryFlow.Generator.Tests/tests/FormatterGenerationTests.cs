using BinaryFlow.Generator.Tests.Infrastructure;
using Microsoft.CodeAnalysis;
using Xunit;

namespace BinaryFlow.Generator.Tests.Tests;

public sealed class FormatterGenerationTests
{
    [Fact]
    public void GeneratedFormatter_ImplementsRequiredInterface()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public int Level { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        var formatter = result.GetFormatterSymbol("PlayerData");

        Assert.NotNull(formatter);

        Assert.Contains(formatter.AllInterfaces, implementedInterface =>
            implementedInterface.OriginalDefinition.ToDisplayString()
            == "BinaryFlow.IBinaryFormatter<T>"
        );
    }

    [Fact]
    public void PrimitiveProperty_GeneratesReadAndWrite()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public int Level { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        using var buffer = new MemoryStream();
        Assert.True(result.OutputCompilation.Emit(buffer).Success);
        var assembly = System.Reflection.Assembly.Load(buffer.ToArray());
        var type = assembly.GetType("PlayerData")!;
        var value = Activator.CreateInstance(type)!;
        type.GetProperty("Level")!.SetValue(value, 123);
        var serialize = typeof(BinarySerializer).GetMethod("Serialize")!.MakeGenericMethod(type);
        var bytes = (byte[])serialize.Invoke(null, new object?[] { value, null })!;
        var deserialize = typeof(BinarySerializer).GetMethod("Deserialize")!.MakeGenericMethod(type);
        var copy = deserialize.Invoke(null, new object?[] { bytes, null });
        Assert.Equal(123, type.GetProperty("Level")!.GetValue(copy));
        Assert.Equal(new byte[] { 123, 0, 0, 0 }, bytes);
    }

    [Fact]
    public void StringProperty_UsesBinaryValueCodec()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public required string Name { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        string generatedCode = result.GetFormatterSource("PlayerData");

        Assert.Contains("BinaryValueCodec.WriteString(writer, context,", generatedCode);

        Assert.Contains("BinaryValueCodec.ReadRequiredString(reader, context)", generatedCode);

        Assert.DoesNotContain("reader.ReadString()", generatedCode);
    }

    [Fact]
    public void ListProperty_UsesCollectionCodec()
    {
        const string source = """
            using BinaryFlow;
            using System.Collections.Generic;

            [BinarySerializable]
            public class PlayerData
            {
                public required List<int> Scores { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        string generatedCode = result.GetFormatterSource("PlayerData");

        Assert.Contains("BinaryCollectionCodec.WriteLength(writer, context,", generatedCode);

        Assert.Contains("BinaryCollectionCodec.ReadLength(reader, context,", generatedCode);
    }

    [Fact]
    public void NestedObject_UsesSerializationContexts()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public required WeaponData Weapon { get; init; }
            }

            [BinarySerializable]
            public class WeaponData
            {
                public int Damage { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        string generatedCode = result.GetFormatterSource("PlayerData");

        Assert.Contains("context.WriteObject<", generatedCode);
        Assert.Contains("context.ReadObject<", generatedCode);

        Assert.DoesNotContain("FormatterRegistry<", generatedCode);
    }

    [Fact]
    public void PrivateAndStaticProperties_AreNotSerialized()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public int Level { get; set; }

                private int Secret { get; set; }

                public static int GlobalCount { get; set; }

                public int ReadOnly => 10;

                public int this[int index]
                {
                    get => index;
                    set { }
                }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        string generatedCode = result.GetFormatterSource("PlayerData");

        Assert.Contains("Level", generatedCode);

        Assert.DoesNotContain("Secret", generatedCode);
        Assert.DoesNotContain("GlobalCount", generatedCode);
        Assert.DoesNotContain("ReadOnly", generatedCode);
        Assert.DoesNotContain("this[", generatedCode);
    }
}
