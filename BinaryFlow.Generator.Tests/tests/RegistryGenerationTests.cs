using System.Linq;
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

        Assert.True(result.HasRegistry());
        Assert.True(result.HasFormatter("PlayerData"));
        Assert.True(result.IsFormatterRegistered("PlayerData"));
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

        Assert.False(result.HasRegistry());
        Assert.False(result.HasFormatter("PlayerData"));
        Assert.False(result.IsFormatterRegistered("PlayerData"));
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

        Assert.True(result.HasRegistry());

        Assert.True(result.HasFormatter("PlayerData"));
        Assert.True(result.HasFormatter("WeaponData"));

        Assert.True(result.IsFormatterRegistered("PlayerData"));
        Assert.True(result.IsFormatterRegistered("WeaponData"));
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

        Assert.True(result.HasRegistry());

        var registry = result.OutputCompilation.GetTypeByMetadataName(
            "BinaryFlow.Generated.FormatterRegistration"
        );

        Assert.NotNull(registry);
        Assert.True(registry.IsStatic);

        var initializer = Assert.Single(registry.GetMembers("Initialize").OfType<IMethodSymbol>());

        Assert.True(initializer.IsStatic);
        Assert.True(initializer.ReturnsVoid);
        Assert.Empty(initializer.Parameters);

        Assert.Contains(initializer.GetAttributes(), attribute =>
            attribute.AttributeClass?.ToDisplayString()
            == "System.Runtime.CompilerServices.ModuleInitializerAttribute"
        );
    }
}
