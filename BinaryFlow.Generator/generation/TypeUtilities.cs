using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation
{
    internal static class TypeUtilities
    {
        private static readonly SymbolDisplayFormat DisplayFormat =
            SymbolDisplayFormat.FullyQualifiedFormat
                .WithMiscellaneousOptions(
                    SymbolDisplayFormat.FullyQualifiedFormat
                        .MiscellaneousOptions |
                    SymbolDisplayMiscellaneousOptions
                        .IncludeNullableReferenceTypeModifier);

        public static string GetTypeName(ITypeSymbol type)
        {
            return type.ToDisplayString(DisplayFormat);
        }

        public static bool IsNullableValueType(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType &&
                   namedType.OriginalDefinition.SpecialType ==
                       SpecialType.System_Nullable_T;
        }

        public static bool AllowsNull(ITypeSymbol type)
        {
            if (IsNullableValueType(type))
                return true;

            return type.IsReferenceType &&
                   type.NullableAnnotation !=
                       NullableAnnotation.NotAnnotated;
        }
    }
}