using BinaryFlow;
using BinaryFlow.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace BinaryFlow.Generator.Tests.Infrastructure;

public static class GeneratorTestHelper
{
    private static readonly CSharpParseOptions ParseOptions =
        new CSharpParseOptions(LanguageVersion.Preview);

    private static readonly MetadataReference[] References =
        CreateReferences();

    public static GeneratorTestResult Run(params string[] sources)
    {
        var syntaxTrees = sources
            .Select((source, index) =>
                CSharpSyntaxTree.ParseText(
                    source,
                    ParseOptions,
                    path: $"Source{index}.cs"))
            .ToArray();

        var compilation = CSharpCompilation.Create(
            assemblyName: "BinaryFlow.TestAssembly",
            syntaxTrees: syntaxTrees,
            references: References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));

        var generator = new BinarySourceGenerator();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: new[] { generator.AsSourceGenerator() },
            parseOptions: ParseOptions);

        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out var outputCompilation,
            out var diagnostics);

        return new GeneratorTestResult(
            compilation,
            outputCompilation,
            driver.GetRunResult(),
            diagnostics);
    }

    public static void AssertSuccessful(GeneratorTestResult result)
    {
        foreach (var generatorResult in result.RunResult.Results)
        {
            Assert.Null(generatorResult.Exception);
        }

        Assert.True(
            !result.Errors.Any(),
            string.Join(
                Environment.NewLine,
                result.Errors.Select(error => error.ToString())));
    }

    private static MetadataReference[] CreateReferences()
    {
        string trustedAssemblies =
            AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string
            ?? throw new InvalidOperationException(
                "Trusted platform assemblies are unavailable");

        return trustedAssemblies
            .Split(Path.PathSeparator)
            .Append(typeof(BinarySerializableAttribute).Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path =>
                (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToArray();
    }
}