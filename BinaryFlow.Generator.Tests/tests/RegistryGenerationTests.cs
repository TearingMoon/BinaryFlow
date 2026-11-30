using BinaryFlow.Generator.Tests.Infrastructure;
using Microsoft.CodeAnalysis;
using Xunit;

namespace BinaryFlow.Generator.Tests.Tests;

public sealed class RegistryGenerationTests
{
    [Fact]
    public void SerializableClass_GeneratesRegistry()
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
            result.HasGeneratedSource(
                "FormatterRegistration.g.cs"));
    }

    [Fact]
    public void NoSerializableClasses_DoesNotGenerateRegistry()
    {
        const string source = """
            public class PlayerData
            {
                public int Level { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.False(
            result.HasGeneratedSource(
                "FormatterRegistration.g.cs"));
    }

    [Fact]
    public void MultipleSerializableClasses_AreRegistered()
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
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        string registry = result.GetGeneratedSource(
            "FormatterRegistration.g.cs");

        Assert.Contains("PlayerDataFormatter()", registry);
        Assert.Contains("WeaponDataFormatter()", registry);
    }

    [Fact]
    public void Registry_ContainsModuleInitializer()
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

        var registry = result.OutputCompilation
            .GetTypeByMetadataName(
                "BinaryFlow.Generated.FormatterRegistration");

        Assert.NotNull(registry);

        var initializer = registry
            .GetMembers("Initialize")
            .OfType<IMethodSymbol>()
            .Single();

        Assert.True(initializer.IsStatic);
        Assert.True(initializer.ReturnsVoid);
        Assert.Empty(initializer.Parameters);

        Assert.Contains(
            initializer.GetAttributes(),
            attribute =>
                attribute.AttributeClass?.ToDisplayString() ==
                "System.Runtime.CompilerServices.ModuleInitializerAttribute");
    }
}