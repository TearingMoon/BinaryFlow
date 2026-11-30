using BinaryFlow.Generator.Analysis;
using BinaryFlow.Generator.Generation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BinaryFlow.Generator
{
    [Generator]
    public sealed class BinarySourceGenerator
        : IIncrementalGenerator
    {
        public void Initialize(
            IncrementalGeneratorInitializationContext context)
        {
            var serializableTypes = context.SyntaxProvider
                .ForAttributeWithMetadataName(
                    "BinaryFlow.BinarySerializableAttribute",
                    static (node, _) => node is TypeDeclarationSyntax,
                    static (ctx, _) => (INamedTypeSymbol)ctx.TargetSymbol);

            var validationResults = serializableTypes
                .Select(static (type, _) =>
                    TypeValidator.Validate(type));

            context.RegisterSourceOutput(
                validationResults,
                static (ctx, result) =>
                {
                    foreach (var diagnostic in result.Diagnostics)
                    {
                        ctx.ReportDiagnostic(diagnostic);
                    }

                    if (result.IsValid)
                    {
                        FormatterEmitter.Generate(
                            ctx,
                            result.Type,
                            result.Members);
                    }
                });

            var validTypes = validationResults
                .Where(static result => result.IsValid)
                .Select(static (result, _) => result.Type);

            context.RegisterSourceOutput(
                validTypes.Collect(),
                static (ctx, types) =>
                    RegistryEmitter.Generate(ctx, types));
        }
    }
}