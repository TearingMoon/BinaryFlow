using System.Text;
using Microsoft.CodeAnalysis;
using BinaryFlow.Generator.Analysis;
using System.Collections.Generic;

namespace BinaryFlow.Generator.Generation
{
    public static class FormatterEmitter
    {
        public static void Generate(
            SourceProductionContext context,
            INamedTypeSymbol type)
        {
            string typeName = type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat);

            string formatterName = $"{type.Name}Formatter";

            var properties = TypeAnalyzer.GetProperties(type);
            var generator = new SerializationCodeGenerator();
            var builder = new StringBuilder();

            var displayFormat = SymbolDisplayFormat.FullyQualifiedFormat
                .WithMiscellaneousOptions(
                    SymbolDisplayFormat.FullyQualifiedFormat.MiscellaneousOptions |
                    SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

            builder.AppendLine("using System.IO;");
            builder.AppendLine("using BinaryFlow;");
            builder.AppendLine("namespace BinaryFlow.Generated");
            builder.AppendLine("{");

            builder.AppendLine(
                $"internal sealed class {formatterName} " +
                $": IBinaryFormatter<{typeName}>");

            builder.AppendLine("{");

            builder.AppendLine(
                $"public void Serialize(BinaryWriter writer, {typeName} value)");

            builder.AppendLine("{");

            foreach (var property in properties)
            {
                generator.GenerateWrite(
                    builder,
                    property.Type,
                    $"value.@{property.Name}");
            }

            builder.AppendLine("}");

            builder.AppendLine(
            $"public {typeName} Deserialize(BinaryReader reader)");

            builder.AppendLine("{");

            var members = new List<(string Property, string Variable)>();

            foreach (var property in properties)
            {
                string variable = generator.GetVariableName("member");

                string propertyType = property.Type.ToDisplayString(displayFormat);

                builder.AppendLine($"{propertyType} {variable};");

                generator.GenerateRead(
                    builder,
                    property.Type,
                    variable);

                members.Add((property.Name, variable));
            }

            builder.AppendLine($"return new {typeName}");
            builder.AppendLine("{");

            foreach (var member in members)
            {
                builder.AppendLine(
                    $"@{member.Property} = {member.Variable},");
            }

            builder.AppendLine("};");
            builder.AppendLine("}");

            builder.AppendLine(
                "private static T[] AllocateArray<T>(int length)");

            builder.AppendLine("{");
            builder.AppendLine("return new T[length];");
            builder.AppendLine("}");

            builder.AppendLine("}");
            builder.AppendLine("}");

            context.AddSource(
                $"{formatterName}.g.cs",
                builder.ToString());
        }
    }
}