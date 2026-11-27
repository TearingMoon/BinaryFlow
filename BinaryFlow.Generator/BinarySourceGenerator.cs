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

            context.RegisterSourceOutput(serializableTypes, static (ctx, type) =>
                FormatterEmitter.Generate(ctx, type)
            );

            context.RegisterSourceOutput(serializableTypes.Collect(), static (ctx, types) =>
                RegistryEmitter.Generate(ctx, types)
            );
        }
    }
}
