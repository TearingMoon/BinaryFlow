using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using BinaryFlow;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace BinaryFlow.Generator.Tests.Tests
{
    public sealed class CustomFormatterGenerationTests
    {
        private const string ValidFormatterSource = """
            public struct Vector3
            {
                public float X;
                public float Y;
                public float Z;
            }

            public sealed class Vector3Formatter
                : IBinaryFormatter<Vector3>
            {
                public void Serialize(
                    BinaryWriter writer,
                    Vector3 value,
                    SerializationContext context)
                {
                    writer.Write(value.X);
                    writer.Write(value.Y);
                    writer.Write(value.Z);
                }

                public Vector3 Deserialize(
                    BinaryReader reader,
                    DeserializationContext context)
                {
                    return new Vector3
                    {
                        X = reader.ReadSingle(),
                        Y = reader.ReadSingle(),
                        Z = reader.ReadSingle()
                    };
                }
            }
            """;

        private const string ValidRegistration = """
            [assembly: BinaryFormatter(
                typeof(Vector3),
                typeof(Vector3Formatter))]
            """;

        private const string ValidModel = """
            [BinarySerializable]
            public class PlayerData
            {
                public Vector3 Position { get; set; }
            }
            """;

        [Fact]
        public void ValidCustomFormatter_Compiles()
        {
            string source = CreateSource(ValidRegistration, ValidFormatterSource, ValidModel);

            var result = RunGenerator(source);

            AssertSuccessful(result);
        }

        [Fact]
        public void CustomFormatter_IsRegistered()
        {
            string source = CreateSource(ValidRegistration, ValidFormatterSource, ValidModel);

            var result = RunGenerator(source);

            AssertSuccessful(result);

            string registration = GetRegistrationSource(result);

            Assert.Contains("FormatterRegistry<global::Vector3>", registration);

            Assert.Contains(".Register(new global::Vector3Formatter())", registration);
        }

        [Fact]
        public void CustomFormatter_WithoutSerializableModels()
        {
            string source = CreateSource(ValidRegistration, ValidFormatterSource);

            var result = RunGenerator(source);

            AssertSuccessful(result);

            string registration = GetRegistrationSource(result);

            Assert.Contains("FormatterRegistry<global::Vector3>", registration);

            Assert.Contains(".Register(new global::Vector3Formatter())", registration);
        }

        [Fact]
        public void CustomFormatter_UsesSerializationContexts()
        {
            string source = CreateSource(ValidRegistration, ValidFormatterSource, ValidModel);

            var result = RunGenerator(source);

            AssertSuccessful(result);

            string formatter = GetFormatterSource(result);

            Assert.Contains("context.WriteObject<global::Vector3>", formatter);

            Assert.Contains("context.ReadObject<global::Vector3>", formatter);
        }

        [Theory]
        [InlineData("Vector3[]")]
        [InlineData("List<Vector3>")]
        [InlineData("Dictionary<int, Vector3>")]
        [InlineData("HashSet<Vector3>")]
        [InlineData("Vector3?")]
        [InlineData("List<Vector3?>")]
        [InlineData("Dictionary<int, List<Vector3>>")]
        public void CustomFormatter_CompositeType_Compiles(string propertyType)
        {
            string model = $$"""
                [BinarySerializable]
                public class CollectionData
                {
                    public {{propertyType}} Values { get; set; }
                }
                """;

            string source = CreateSource(ValidRegistration, ValidFormatterSource, model);

            var result = RunGenerator(source);

            AssertSuccessful(result);
        }

        [Fact]
        public void IncorrectFormatterInterface_IsRejected()
        {
            const string formatter = """
                public struct Vector3
                {
                    public float X;
                }

                public sealed class Vector3Formatter
                {
                }
                """;

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void IncorrectFormatterGenericArgument_IsRejected()
        {
            const string formatter = """
                public struct Vector3
                {
                    public float X;
                }

                public sealed class Vector3Formatter
                    : IBinaryFormatter<int>
                {
                    public void Serialize(
                        BinaryWriter writer,
                        int value,
                        SerializationContext context)
                    {
                        writer.Write(value);
                    }

                    public int Deserialize(
                        BinaryReader reader,
                        DeserializationContext context)
                    {
                        return reader.ReadInt32();
                    }
                }
                """;

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void AbstractFormatter_IsRejected()
        {
            string formatter = ValidFormatterSource.Replace(
                "public sealed class Vector3Formatter",
                "public abstract class Vector3Formatter"
            );

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void PrivateConstructor_IsRejected()
        {
            string formatter = ValidFormatterSource.Replace(
                "public void Serialize(",
                """
                private Vector3Formatter()
                {
                }

                public void Serialize(
                """
            );

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void ParameterizedConstructor_IsRejected()
        {
            string formatter = ValidFormatterSource.Replace(
                "public void Serialize(",
                """
                public Vector3Formatter(int value)
                {
                }

                public void Serialize(
                """
            );

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void DuplicateRegistration_IsRejected()
        {
            string registration = ValidRegistration + Environment.NewLine + ValidRegistration;

            string source = CreateSource(registration, ValidFormatterSource);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void BuiltInTypeRegistration_IsRejected()
        {
            const string registration = """
                [assembly: BinaryFormatter(
                    typeof(int),
                    typeof(IntFormatter))]
                """;

            const string formatter = """
                public sealed class IntFormatter
                    : IBinaryFormatter<int>
                {
                    public void Serialize(
                        BinaryWriter writer,
                        int value,
                        SerializationContext context)
                    {
                        writer.Write(value);
                    }

                    public int Deserialize(
                        BinaryReader reader,
                        DeserializationContext context)
                    {
                        return reader.ReadInt32();
                    }
                }
                """;

            string source = CreateSource(registration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void SerializableTypeRegistration_IsRejected()
        {
            string formatter = ValidFormatterSource.Replace(
                "public struct Vector3",
                """
                [BinarySerializable]
                public struct Vector3
                """
            );

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");
        }

        [Fact]
        public void UnregisteredCustomType_IsRejected()
        {
            string source = CreateSource(string.Empty, ValidFormatterSource, ValidModel);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0001");
        }

        [Fact]
        public void InvalidCustomFormatter_IsNotRegistered()
        {
            const string formatter = """
                public struct Vector3
                {
                    public float X;
                }

                public sealed class Vector3Formatter
                {
                }
                """;

            string source = CreateSource(ValidRegistration, formatter);

            var result = RunGenerator(source);

            AssertDiagnostic(result, "BF0011");

            Assert.DoesNotContain(result.GeneratedSources, generated =>
                generated.SourceText.ToString().Contains("new global::Vector3Formatter()")
            );
        }

        private static string CreateSource(
            string registrations,
            string formatter,
            string models = ""
        )
        {
            return $$"""
                #nullable enable

                using System;
                using System.IO;
                using System.Collections.Generic;
                using BinaryFlow;

                {{registrations}}

                {{formatter}}

                {{models}}
                """;
        }

        private static TestResult RunGenerator(string source)
        {
            var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);

            var syntaxTree = CSharpSyntaxTree.ParseText(source, parseOptions);

            string platformAssemblies = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;

            var references = platformAssemblies
                .Split(Path.PathSeparator)
                .Append(typeof(BinarySerializer).Assembly.Location)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(path => MetadataReference.CreateFromFile(path));

            var compilation = CSharpCompilation.Create(
                assemblyName: "CustomFormatterTestAssembly",
                syntaxTrees: new[] { syntaxTree },
                references: references,
                options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
            );

            var generator = new BinarySourceGenerator();

            GeneratorDriver driver = CSharpGeneratorDriver.Create(
                generators: new[] { generator.AsSourceGenerator() },
                parseOptions: parseOptions
            );

            driver = driver.RunGeneratorsAndUpdateCompilation(
                compilation,
                out var outputCompilation,
                out var generatorDiagnostics
            );

            var generatedSources = driver
                .GetRunResult()
                .Results.SelectMany(result => result.GeneratedSources)
                .ToImmutableArray();

            return new TestResult(
                generatedSources,
                generatorDiagnostics,
                outputCompilation.GetDiagnostics()
            );
        }

        private static void AssertSuccessful(TestResult result)
        {
            var errors = result
                .GeneratorDiagnostics.Concat(result.CompilationDiagnostics)
                .Where(diagnostic =>
                    diagnostic.Severity == DiagnosticSeverity.Error
                    || diagnostic.Id == "CS8785"
                    || diagnostic.Id == "CS8784"
                )
                .ToArray();

            Assert.True(
                errors.Length == 0,
                string.Join(Environment.NewLine, errors.Select(error => error.ToString()))
            );
        }

        private static void AssertDiagnostic(TestResult result, string diagnosticId)
        {
            Assert.Contains(result.GeneratorDiagnostics, diagnostic =>
                diagnostic.Id == diagnosticId
            );
        }

        private static string GetRegistrationSource(TestResult result)
        {
            return result
                .GeneratedSources.Single(source => source.HintName == "FormatterRegistration.g.cs")
                .SourceText.ToString();
        }

        private static string GetFormatterSource(TestResult result)
        {
            return result
                .GeneratedSources.Single(source =>
                    source.HintName.EndsWith("Formatter.g.cs", StringComparison.Ordinal)
                )
                .SourceText.ToString();
        }

        private sealed class TestResult
        {
            public ImmutableArray<GeneratedSourceResult> GeneratedSources { get; }

            public ImmutableArray<Diagnostic> GeneratorDiagnostics { get; }

            public ImmutableArray<Diagnostic> CompilationDiagnostics { get; }

            public TestResult(
                ImmutableArray<GeneratedSourceResult> generatedSources,
                ImmutableArray<Diagnostic> generatorDiagnostics,
                ImmutableArray<Diagnostic> compilationDiagnostics
            )
            {
                GeneratedSources = generatedSources;
                GeneratorDiagnostics = generatorDiagnostics;
                CompilationDiagnostics = compilationDiagnostics;
            }
        }
    }
}
