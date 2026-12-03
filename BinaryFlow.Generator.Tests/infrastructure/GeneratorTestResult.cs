using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BinaryFlow.Generator.Generation;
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
        ImmutableArray<Diagnostic> generatorDiagnostics
    )
    {
        InputCompilation = inputCompilation;
        OutputCompilation = outputCompilation;
        RunResult = runResult;
        GeneratorDiagnostics = generatorDiagnostics;

        CompilationDiagnostics = outputCompilation.GetDiagnostics();
    }

    public ImmutableArray<GeneratedSourceResult> GeneratedSources =>
        RunResult.Results.SelectMany(result => result.GeneratedSources).ToImmutableArray();

    public IEnumerable<Diagnostic> Errors =>
        GeneratorDiagnostics
            .Concat(CompilationDiagnostics)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Distinct();

    public IEnumerable<Diagnostic> Warnings =>
        GeneratorDiagnostics
            .Concat(CompilationDiagnostics)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Warning)
            .Distinct();

    public string GetGeneratedSource(string hintName)
    {
        foreach (var source in GeneratedSources)
        {
            if (source.HintName == hintName)
                return source.SourceText.ToString();
        }

        string availableSources = string.Join(
            ", ",
            GeneratedSources.Select(source => source.HintName)
        );

        throw new InvalidOperationException(
            $"Generated source '{hintName}' was not found. "
                + $"Available sources: {availableSources}"
        );
    }

    public bool HasGeneratedSource(string hintName)
    {
        return GeneratedSources.Any(source => source.HintName == hintName);
    }

    public INamedTypeSymbol GetModelSymbol(string metadataName)
    {
        return InputCompilation.GetTypeByMetadataName(metadataName)
            ?? throw new InvalidOperationException($"Model type '{metadataName}' was not found.");
    }

    public string GetFormatterName(INamedTypeSymbol type)
    {
        return FormatterNaming.GetFormatterName(type);
    }

    public string GetFormatterName(string metadataName)
    {
        return GetFormatterName(GetModelSymbol(metadataName));
    }

    public string GetFormatterHintName(string metadataName)
    {
        return FormatterNaming.GetHintName(GetModelSymbol(metadataName));
    }

    public string GetFormatterSource(INamedTypeSymbol type)
    {
        return GetGeneratedSource(FormatterNaming.GetHintName(type));
    }

    public string GetFormatterSource(string metadataName)
    {
        return GetFormatterSource(GetModelSymbol(metadataName));
    }

    public bool HasFormatter(string metadataName)
    {
        return HasGeneratedSource(GetFormatterHintName(metadataName));
    }

    public INamedTypeSymbol? GetFormatterSymbol(string metadataName)
    {
        string formatterName = GetFormatterName(metadataName);

        return OutputCompilation.GetTypeByMetadataName($"BinaryFlow.Generated.{formatterName}");
    }

    public string GetRegistrySource()
    {
        return GetGeneratedSource("FormatterRegistration.g.cs");
    }

    public bool HasRegistry()
    {
        return HasGeneratedSource("FormatterRegistration.g.cs");
    }

    public bool IsFormatterRegistered(string metadataName)
    {
        if (!HasRegistry())
            return false;

        var type = GetModelSymbol(metadataName);

        string typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        string formatterName = GetFormatterName(type);

        string registration =
            $"FormatterRegistry<{typeName}>" + $".Register(new {formatterName}());";

        return GetRegistrySource().Contains(registration);
    }
}
