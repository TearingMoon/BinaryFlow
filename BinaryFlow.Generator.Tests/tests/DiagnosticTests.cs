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

    [Fact]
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

    [Fact]
    public void UnsupportedType_ReportsDiagnostic()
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

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic =>
                diagnostic.Id == "BF0001" &&
                diagnostic.Severity == DiagnosticSeverity.Error);

        Assert.False(
            result.HasGeneratedSource("TestDataFormatter.g.cs"));

        Assert.False(
            result.HasGeneratedSource("FormatterRegistration.g.cs"));

        Assert.All(
            result.RunResult.Results,
            generatorResult =>
                Assert.Null(generatorResult.Exception));
    }

    [Fact]
    public void UnsupportedNestedType_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;
            using System;
            using System.Collections.Generic;

            [BinarySerializable]
            public class TestData
            {
                public required Dictionary<string, List<Uri>>
                    Values { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0001");

        Assert.False(
            result.HasGeneratedSource("TestDataFormatter.g.cs"));
    }

    [Fact]
    public void InaccessibleConstructor_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class TestData
            {
                private TestData()
                {
                }

                public int Value { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0003");

        Assert.False(
            result.HasGeneratedSource("TestDataFormatter.g.cs"));
    }

    [Fact]
    public void RequiredField_CompilesSuccessfully()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class TestData
            {
                public required string Name;
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        GeneratorTestHelper.AssertSuccessful(result);
    }

    [Fact]
    public void IgnoredRequiredField_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class TestData
            {
                [BinaryIgnore]
                public required string Name;
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0005");
    }

    [Fact]
    public void AbstractClass_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public abstract class TestData
            {
                public int Value { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0006");
    }

    [Fact]
    public void GenericClass_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class TestData<T>
            {
                public required T Value { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0006");
    }

    [Fact]
    public void InheritedClass_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            public class BaseData
            {
                public int Id { get; set; }
            }

            [BinarySerializable]
            public class TestData : BaseData
            {
                public int Value { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0007");
    }

    [Fact]
    public void ValidAndInvalidTypes_OnlyRegistersValidTypes()
    {
        const string source = """
            using BinaryFlow;
            using System;

            [BinarySerializable]
            public class ValidData
            {
                public int Value { get; set; }
            }

            [BinarySerializable]
            public class InvalidData
            {
                public required Uri Value { get; init; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0001");

        Assert.True(
            result.HasGeneratedSource("ValidDataFormatter.g.cs"));

        Assert.False(
            result.HasGeneratedSource("InvalidDataFormatter.g.cs"));

        string registry = result.GetGeneratedSource(
            "FormatterRegistration.g.cs");

        Assert.Contains("ValidDataFormatter()", registry);

        Assert.DoesNotContain("InvalidDataFormatter()", registry);
    }

    [Fact]
    public void DuplicateMemberId_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class TestData
            {
                [BinaryMember(0)]
                public int First { get; set; }

                [BinaryMember(0)]
                public int Second { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0002");

        Assert.False(
            result.HasGeneratedSource("TestDataFormatter.g.cs"));
    }

    [Fact]
    public void NegativeMemberId_ReportsDiagnostic()
    {
        const string source = """
            using BinaryFlow;

            [BinarySerializable]
            public class TestData
            {
                [BinaryMember(-1)]
                public int Value { get; set; }
            }
            """;

        var result = GeneratorTestHelper.Run(source);

        Assert.Contains(
            result.GeneratorDiagnostics,
            diagnostic => diagnostic.Id == "BF0008");
    }
}