using System.Collections.Immutable;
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
            var serializableTypes = context.SyntaxProvider.ForAttributeWithMetadataName(
                "BinaryFlow.BinarySerializableAttribute",
                static (node, _) => node is TypeDeclarationSyntax,
                static (ctx, _) => (INamedTypeSymbol)ctx.TargetSymbol
            );

            var validationResults = serializableTypes.Select(
                static (type, _) => TypeValidator.Validate(type)
            );

            var validatedModels = validationResults
                .Collect()
                .Select(static (results, _) => ModelDependencyValidator.Validate(results));

            context.RegisterSourceOutput(validatedModels, static (ctx, results) =>
            {
                var validTypes = ImmutableArray.CreateBuilder<INamedTypeSymbol>();

                foreach (var result in results)
                {
                    foreach (var diagnostic in result.Diagnostics)
                    {
                        ctx.ReportDiagnostic(diagnostic);
                    }

                    if (!result.IsValid)
                        continue;

                    FormatterEmitter.Generate(ctx, result.Type, result.Members);

                    validTypes.Add(result.Type);
                }

                RegistryEmitter.Generate(ctx, validTypes.ToImmutable());
            });
        }
    }
}
