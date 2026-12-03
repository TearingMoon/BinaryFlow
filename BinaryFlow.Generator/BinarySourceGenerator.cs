using System.Collections.Immutable;
using System.Linq;
using BinaryFlow.Generator.Analysis;
using BinaryFlow.Generator.Generation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BinaryFlow.Generator
{
    [Generator]
    public sealed class BinarySourceGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            var customFormatters = context.CompilationProvider.Select(
                static (compilation, _) => CustomFormatterAnalyzer.Analyze(compilation)
            );

            var customTypes = customFormatters.Select(
                static (result, _) =>
                    result
                        .Registrations.Select(registration => registration.Target)
                        .ToImmutableArray()
            );

            var serializableTypes = context.SyntaxProvider.ForAttributeWithMetadataName(
                "BinaryFlow.BinarySerializableAttribute",
                static (node, _) => node is TypeDeclarationSyntax,
                static (ctx, _) => (INamedTypeSymbol)ctx.TargetSymbol
            );

            var validationResults = serializableTypes
                .Combine(customTypes)
                .Select(static (pair, _) => TypeValidator.Validate(pair.Left, pair.Right));

            var validatedModels = validationResults
                .Collect()
                .Select(static (results, _) => ModelDependencyValidator.Validate(results));

            var generationInput = validatedModels.Combine(customFormatters);

            context.RegisterSourceOutput(generationInput, static (ctx, input) =>
            {
                var results = input.Left;
                var custom = input.Right;

                var validTypes = ImmutableArray.CreateBuilder<INamedTypeSymbol>();

                var supportedCustomTypes = custom
                    .Registrations.Select(registration => registration.Target)
                    .ToImmutableArray();

                foreach (var diagnostic in custom.Diagnostics)
                {
                    ctx.ReportDiagnostic(diagnostic);
                }

                foreach (var result in results)
                {
                    foreach (var diagnostic in result.Diagnostics)
                    {
                        ctx.ReportDiagnostic(diagnostic);
                    }

                    if (!result.IsValid)
                        continue;

                    FormatterEmitter.Generate(
                        ctx,
                        result.Type,
                        result.Members,
                        supportedCustomTypes
                    );

                    validTypes.Add(result.Type);
                }

                RegistryEmitter.Generate(ctx, validTypes.ToImmutable(), custom.Registrations);
            });
        }
    }
}
