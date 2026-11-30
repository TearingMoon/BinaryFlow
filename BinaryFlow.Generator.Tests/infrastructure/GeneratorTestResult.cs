using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Tests.Infrastructure;

public sealed class GeneratorTestResult
{
    public Compilation InputCompilation { get; }

    public Compilation OutputCompilation { get; }

    public GeneratorDriverRunResult RunResult { get; }

    public ImmutableArray<Diagnostic> GeneratorDiagnostics { get; }

    public ImmutableArray<Diagnostic> CompilationDiagnostics { get; }

    public GeneratorTestResult(
        Compilation inputCompilation,
        Compilation outputCompilation,
        GeneratorDriverRunResult runResult,
        ImmutableArray<Diagnostic> generatorDiagnostics)
    {
        InputCompilation = inputCompilation;
        OutputCompilation = outputCompilation;
        RunResult = runResult;
        GeneratorDiagnostics = generatorDiagnostics;

        CompilationDiagnostics =
            outputCompilation.GetDiagnostics();
    }

    public ImmutableArray<GeneratedSourceResult> GeneratedSources =>
        RunResult.Results
            .SelectMany(result => result.GeneratedSources)
            .ToImmutableArray();

    public IEnumerable<Diagnostic> Errors =>
        GeneratorDiagnostics
            .Concat(CompilationDiagnostics)
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error)
            .Distinct();

    public IEnumerable<Diagnostic> Warnings =>
        GeneratorDiagnostics
            .Concat(CompilationDiagnostics)
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Warning)
            .Distinct();

    public string GetGeneratedSource(string hintName)
    {
        return GeneratedSources
            .Single(source => source.HintName == hintName)
            .SourceText
            .ToString();
    }

    public bool HasGeneratedSource(string hintName)
    {
        return GeneratedSources.Any(
            source => source.HintName == hintName);
    }
}