using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation
{
    public static class RegistryEmitter
    {
        public static void Generate(
            SourceProductionContext context,
            ImmutableArray<INamedTypeSymbol> types)
        {
            if (types.IsDefaultOrEmpty)
                return;

            var builder = new StringBuilder();

            builder.AppendLine("using BinaryFlow;");
            builder.AppendLine("using System.Runtime.CompilerServices;");
            builder.AppendLine();
            builder.AppendLine("namespace BinaryFlow.Generated");
            builder.AppendLine("{");
            builder.AppendLine("    internal static class FormatterRegistration");
            builder.AppendLine("    {");
            builder.AppendLine("        [ModuleInitializer]");
            builder.AppendLine("        internal static void Initialize()");
            builder.AppendLine("        {");

            foreach (var type in types)
            {
                string typeName = type.ToDisplayString(
                    SymbolDisplayFormat.FullyQualifiedFormat);

                string formatterName = $"{type.Name}Formatter";

                builder.AppendLine(
                    $"            FormatterRegistry<{typeName}>.Register(new {formatterName}());");
            }

            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine("}");

            context.AddSource(
                "FormatterRegistration.g.cs",
                builder.ToString());
        }
    }
}