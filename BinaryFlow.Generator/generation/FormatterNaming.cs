using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation
{
    public static class FormatterNaming
    {
        public static string GetFormatterName(INamedTypeSymbol type)
        {
            string fullName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            string hash = ComputeHash(fullName);

            return $"__BF_{hash}Formatter";
        }

        public static string GetHintName(INamedTypeSymbol type)
        {
            return $"{GetFormatterName(type)}.g.cs";
        }

        private static string ComputeHash(string value)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] input = Encoding.UTF8.GetBytes(value);
                byte[] hash = sha256.ComputeHash(input);

                return BitConverter.ToString(hash).Replace("-", string.Empty);
            }
        }
    }
}
