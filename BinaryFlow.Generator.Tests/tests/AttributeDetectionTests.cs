using BinaryFlow.Generator.Tests.Infrastructure;
using Xunit;

namespace BinaryFlow.Generator.Tests.Tests;

public sealed class AttributeDetectionTests
{
    [Fact]
    public void SerializableClass_GeneratesFormatter()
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

        Assert.True(
            result.HasGeneratedSource("PlayerDataFormatter.g.cs"));
    }

    [Fact]
    public void UnmarkedClass_DoesNotGenerateFormatter()
    {
        const string source = """
            public class PlayerData
            {
                public int Level { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.Empty(result.GeneratedSources);
    }

    [Fact]
    public void MultipleSerializableClasses_GenerateMultipleFormatters()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public int Level { get; set; }
            }

            [BinarySerializable]
            public class WeaponData
            {
                public int Damage { get; set; }
            }

            public class IgnoredData
            {
                public int Value { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.True(
            result.HasGeneratedSource("PlayerDataFormatter.g.cs"));

        Assert.True(
            result.HasGeneratedSource("WeaponDataFormatter.g.cs"));

        Assert.False(
            result.HasGeneratedSource("IgnoredDataFormatter.g.cs"));

        Assert.Equal(3, result.GeneratedSources.Length);
    }

    [Fact]
    public void FullyQualifiedAttribute_GeneratesFormatter()
    {
        const string source = """
            [BinaryFlow.BinarySerializableAttribute]
            public class PlayerData
            {
                public int Level { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.True(
            result.HasGeneratedSource("PlayerDataFormatter.g.cs"));
    }

    [Fact]
    public void UnrelatedAttributeWithSameName_IsIgnored()
    {
        const string source = """
            namespace OtherLibrary
            {
                public class BinarySerializableAttribute
                    : System.Attribute
                {
                }

                [BinarySerializable]
                public class PlayerData
                {
                    public int Level { get; set; }
                }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.Empty(result.GeneratedSources);
    }
}