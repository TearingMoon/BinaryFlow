using BinaryFlow.Generator.Tests.Infrastructure;
using Microsoft.CodeAnalysis;
using Xunit;

namespace BinaryFlow.Generator.Tests.Tests;

public sealed class DiagnosticTests
{
    [Fact]
    public void UnsupportedType_IsRejected()
    {
        const string source = """
            using BinaryFlow;
            using System;

            [BinarySerializable]
            public class TestData
            {
                public required Uri Value { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        bool hasGeneratorException =
            result.RunResult.Results.Any(
                generatorResult =>
                    generatorResult.Exception != null);

        bool hasErrors = result.Errors.Any();

        Assert.True(
            hasGeneratorException || hasErrors,
            "Unsupported type was not rejected");
    }

    [Fact]
    public void InaccessibleConstructor_ProducesCompilationError()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class PlayerData
            {
                private PlayerData()
                {
                }

                public int Level { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.NotEmpty(result.Errors);
    }

    [Fact(Skip = "Unique formatter naming is not implemented")]
    public void TypesWithSameName_GenerateUniqueFormatters()
    {
        const string source = """
            using BinaryFlow;

            namespace Game
            {
                [BinarySerializable]
                public class Data
                {
                    public int Level { get; set; }
                }
            }

            namespace Network
            {
                [BinarySerializable]
                public class Data
                {
                    public float Latency { get; set; }
                }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);

        Assert.Equal(
            3,
            result.GeneratedSources.Length);
    }
}