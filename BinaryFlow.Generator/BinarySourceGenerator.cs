using System;
using System.Collections.Immutable;
using System.Text;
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
                Generate(ctx, type)
            );

            context.RegisterSourceOutput(serializableTypes.Collect(), static (ctx, types) =>
                GenerateRegistry(ctx, types)
            );
        }

        private static void Generate(SourceProductionContext context, INamedTypeSymbol type)
        {
            string typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            string formatterName = $"{type.Name}Formatter";

            var properties = TypeAnalyzer.GetProperties(type);

            var builder = new StringBuilder();

            builder.AppendLine("using System.IO;");
            builder.AppendLine("using BinaryFlow;");
            builder.AppendLine("namespace BinaryFlow.Generated");
            builder.AppendLine("{");

            builder.AppendLine(
                $"public sealed class {formatterName} : IBinaryFormatter<{typeName}>"
            );

            builder.AppendLine("{");

            builder.AppendLine($"public void Serialize(BinaryWriter writer, {typeName} value)");

            builder.AppendLine("{");

            foreach (var property in properties)
            {
                builder.AppendLine($"writer.Write(value.@{property.Name});");
            }

            builder.AppendLine("}");

            builder.AppendLine($"public {typeName} Deserialize(BinaryReader reader)");

            builder.AppendLine("{");
            builder.AppendLine($"return new {typeName}");
            builder.AppendLine("{");

            foreach (var property in properties)
            {
                builder.AppendLine($"@{property.Name} = {GetReadExpression(property.Type)},");
            }

            builder.AppendLine("};");
            builder.AppendLine("}");
            builder.AppendLine("}");
            builder.AppendLine("}");

            context.AddSource($"{formatterName}.g.cs", builder.ToString());
        }

        private static void GenerateRegistry(
            SourceProductionContext context,
            ImmutableArray<INamedTypeSymbol> types
        )
        {
            var builder = new StringBuilder();

            builder.AppendLine("using BinaryFlow;");
            builder.AppendLine("using System.Runtime.CompilerServices;");
            builder.AppendLine("namespace BinaryFlow.Generated");
            builder.AppendLine("{");
            builder.AppendLine("    internal static class FormatterRegistration");
            builder.AppendLine("    {");
            builder.AppendLine("        [ModuleInitializer]");
            builder.AppendLine("        internal static void Initialize()");
            builder.AppendLine("        {");

            foreach (var type in types)
            {
                string typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

                string formatterName = $"{type.Name}Formatter";

                builder.AppendLine(
                    $"FormatterRegistry<{typeName}>.Register(new {formatterName}());"
                );
            }

            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine("}");

            context.AddSource("FormatterRegistration.g.cs", builder.ToString());
        }

        private static string GetReadExpression(ITypeSymbol type)
        {
            return type.SpecialType switch
            {
                SpecialType.System_Boolean => "reader.ReadBoolean()",
                SpecialType.System_Byte => "reader.ReadByte()",
                SpecialType.System_Int16 => "reader.ReadInt16()",
                SpecialType.System_Int32 => "reader.ReadInt32()",
                SpecialType.System_Int64 => "reader.ReadInt64()",
                SpecialType.System_UInt32 => "reader.ReadUInt32()",
                SpecialType.System_Single => "reader.ReadSingle()",
                SpecialType.System_Double => "reader.ReadDouble()",
                SpecialType.System_Decimal => "reader.ReadDecimal()",
                SpecialType.System_String => "reader.ReadString()",

                _ => throw new NotSupportedException($"Unsupported type: {type.Name}"),
            };
        }
    }
}
