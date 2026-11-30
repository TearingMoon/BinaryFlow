using System;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation
{
    internal static class FormatterNaming
    {
        private const string ReservedPrefix = "__BF_";

        public static string GetFormatterName(INamedTypeSymbol type)
        {
            if (type.ContainingNamespace.IsGlobalNamespace &&
                type.ContainingType == null &&
                !type.Name.StartsWith(
                    ReservedPrefix, StringComparison.Ordinal))
            {
                return $"{type.Name}Formatter";
            }

            string fullName = type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat);

            var builder = new StringBuilder(ReservedPrefix);

            foreach (char character in fullName)
            {
                builder.Append(
                    ((int)character).ToString(
                        "X4", CultureInfo.InvariantCulture));
            }

            builder.Append("Formatter");

            return builder.ToString();
        }

        public static string GetHintName(INamedTypeSymbol type)
        {
            return $"{GetFormatterName(type)}.g.cs";
        }
    }
}