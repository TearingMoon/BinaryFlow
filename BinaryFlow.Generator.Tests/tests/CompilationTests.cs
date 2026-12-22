using BinaryFlow.Generator.Tests.Infrastructure;
using Microsoft.CodeAnalysis;
using Xunit;


namespace BinaryFlow.Generator.Tests.Tests;

public sealed class CompilationTests
{
    [Theory]
    [InlineData("int")]
    [InlineData("float")]
    [InlineData("double")]
    [InlineData("decimal")]
    [InlineData("string")]
    [InlineData("string?")]
    [InlineData("int?")]
    [InlineData("byte[]")]
    [InlineData("byte[]?")]
    [InlineData("List<byte[]?>")]
    [InlineData("int[]")]
    [InlineData("int[]?")]
    [InlineData("int[][]")]
    [InlineData("string?[]")]
    [InlineData("string?[]?")]
    [InlineData("List<int>")]
    [InlineData("List<int?>")]
    [InlineData("List<string?>?")]
    [InlineData("Dictionary<string, int>")]
    [InlineData("Dictionary<string, List<int?>>")]
    [InlineData("List<Dictionary<string, int[]>>")]
    [InlineData("DateTime")]
    [InlineData("DateTime?")]
    [InlineData("DateTimeOffset")]
    [InlineData("DateTimeOffset?")]
    [InlineData("TimeSpan")]
    [InlineData("TimeSpan?")]
    [InlineData("Guid")]
    [InlineData("Guid?")]
    [InlineData("HashSet<int>")]
    [InlineData("HashSet<int?>")]
    [InlineData("HashSet<string?>?")]
    [InlineData("List<Guid>")]
    [InlineData("Dictionary<Guid, DateTimeOffset>")]
    [InlineData("Dictionary<Guid, List<DateTimeOffset?>>")]
    public void SupportedPropertyType_CompilesWithoutErrors(
        string propertyType)
    {
        string source = $$"""
            using BinaryFlow;
            using System.Collections.Generic;
            using System;

            [BinarySerializable]
            public class TestData
            {
                public required {{propertyType}} Value { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.Empty(
            result.CompilationDiagnostics.Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Warning &&
                diagnostic.Id.StartsWith("CS86")));
    }

    [Fact]
    public void SerializableStruct_CompilesWithoutErrors()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public struct VectorData
            {
                public float X { get; init; }
                public float Y { get; init; }
                public float Z { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);
    }

    [Fact]
    public void RecursiveType_CompilesWithoutErrors()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class Node
            {
                public required string Name { get; init; }
                public Node? Next { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);
    }

    [Fact]
    public void TypesInDifferentFiles_CompileWithoutErrors()
    {
        const string firstSource = """
            using BinaryFlow;

            namespace Game;

            [BinarySerializable]
            public class PlayerData
            {
                public required WeaponData Weapon { get; init; }
            }
            """;

        const string secondSource = """
            using BinaryFlow;

            namespace Game;

            [BinarySerializable]
            public class WeaponData
            {
                public int Damage { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(
            firstSource,
            secondSource);

        GeneratorTestHelper.AssertSuccessful(result);
    }

    [Fact]
    public void GeneratedCompilation_CanEmitAssembly()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                public required string Name { get; init; }
                public int Level { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        using var stream = new MemoryStream();

        var emitResult =
            result.OutputCompilation.Emit(stream);

        Assert.True(
            emitResult.Success,
            string.Join(
                Environment.NewLine,
                emitResult.Diagnostics));

        Assert.True(stream.Length > 0);
    }
}
