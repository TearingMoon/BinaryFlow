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

            var customTypes = customFormatters.Combine(context.CompilationProvider).Select(
                static (pair, _) =>
                {
                    var targets = pair.Left.Registrations.Select(r => r.Target).ToImmutableArray();
                    // Referenced assemblies own their registrations. Only import type support.
                    var attribute = pair.Right.GetTypeByMetadataName("BinaryFlow.BinaryFormatterAttribute");
                    if (attribute == null) return targets;
                    return targets.AddRange(pair.Right.SourceModule.ReferencedAssemblySymbols
                        .SelectMany(a => a.GetAttributes())
                        .Where(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attribute)
                            && a.ConstructorArguments.Length == 2)
                        .Select(a => a.ConstructorArguments[0].Value)
                        .OfType<INamedTypeSymbol>());
                });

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

            var unity = context.ParseOptionsProvider.Select(static (options, _) =>
                options.PreprocessorSymbolNames.Contains("UNITY_6000_0_OR_NEWER"));
            var generationInput = validatedModels.Combine(customFormatters).Combine(customTypes).Combine(unity);

            context.RegisterSourceOutput(generationInput, static (ctx, input) =>
            {
                var results = input.Left.Left.Left;
                var custom = input.Left.Left.Right;

                var validTypes = ImmutableArray.CreateBuilder<INamedTypeSymbol>();

                var supportedCustomTypes = input.Left.Right;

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

                RegistryEmitter.Generate(ctx, validTypes.ToImmutable(), custom.Registrations, input.Right);
            });
        }
    }
}
