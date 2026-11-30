using System.Linq;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Analysis
{
    public static class TypeAnalyzer
    {
        public static IPropertySymbol[] GetProperties(
            INamedTypeSymbol type)
        {
            return type.GetMembers()
                .OfType<IPropertySymbol>()
                .Where(property =>
                    !property.IsStatic &&
                    !property.IsIndexer &&
                    property.DeclaredAccessibility ==
                        Accessibility.Public &&
                    property.GetMethod != null &&
                    property.GetMethod.DeclaredAccessibility ==
                        Accessibility.Public &&
                    property.SetMethod != null &&
                    property.SetMethod.DeclaredAccessibility ==
                        Accessibility.Public)
                .ToArray();
        }
    }
}