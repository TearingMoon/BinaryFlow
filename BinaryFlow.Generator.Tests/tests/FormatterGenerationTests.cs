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

        var formatter = result.OutputCompilation
            .GetTypeByMetadataName(
                "BinaryFlow.Generated.PlayerDataFormatter");

        Assert.NotNull(formatter);

        Assert.Contains(
            formatter.AllInterfaces,
            implementedInterface =>
                implementedInterface.OriginalDefinition
                    .ToDisplayString() ==
                "BinaryFlow.IBinaryFormatter<T>");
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

        string generatedCode = result.GetGeneratedSource(
            "PlayerDataFormatter.g.cs");

        Assert.Contains("writer.Write(", generatedCode);
        Assert.Contains("reader.ReadInt32()", generatedCode);
    }

    [Fact]
    public void StringProperty_UsesSerializationContexts()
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

        string generatedCode = result.GetGeneratedSource(
            "PlayerDataFormatter.g.cs");

        Assert.Contains("context.WriteString(", generatedCode);
        Assert.Contains("context.ReadString(reader)", generatedCode);
        Assert.Contains("context.ReadBoolean(reader)", generatedCode);

        Assert.DoesNotContain("reader.ReadString()", generatedCode);
    }

    [Fact]
    public void ListProperty_UsesCollectionValidation()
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

        string generatedCode = result.GetGeneratedSource(
            "PlayerDataFormatter.g.cs");

        int validations = generatedCode
            .Split(
                "context.ValidateCollectionLength(",
                StringSplitOptions.None)
            .Length - 1;

        Assert.Equal(2, validations);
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

        string generatedCode = result.GetGeneratedSource(
            "PlayerDataFormatter.g.cs");

        Assert.Contains("context.WriteObject<", generatedCode);
        Assert.Contains("context.ReadObject<", generatedCode);

        Assert.DoesNotContain(
            "FormatterRegistry<",
            generatedCode);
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

        string generatedCode = result.GetGeneratedSource(
            "PlayerDataFormatter.g.cs");

        Assert.Contains("Level", generatedCode);

        Assert.DoesNotContain("Secret", generatedCode);
        Assert.DoesNotContain("GlobalCount", generatedCode);
        Assert.DoesNotContain("ReadOnly", generatedCode);
        Assert.DoesNotContain("this[", generatedCode);
    }
}