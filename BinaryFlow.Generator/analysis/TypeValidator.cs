using System.Collections.Immutable;
using System.Linq;
using BinaryFlow.Generator.Diagnostics;
using BinaryFlow.Generator.Generation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BinaryFlow.Generator.Analysis
{
    internal static class TypeValidator
    {
        public static TypeValidationResult Validate(
            INamedTypeSymbol type)
        {
            var diagnostics =
                ImmutableArray.CreateBuilder<Diagnostic>();

            ValidateDeclaration(type, diagnostics);

            if (diagnostics.Count == 0)
            {
                ValidateConstructor(type, diagnostics);
                ValidateProperties(type, diagnostics);
                ValidateRequiredMembers(type, diagnostics);
            }

            return new TypeValidationResult(
                type,
                diagnostics.ToImmutable());
        }

        private static void ValidateDeclaration(
            INamedTypeSymbol type,
            ImmutableArray<Diagnostic>.Builder diagnostics)
        {
            if (type.TypeKind != TypeKind.Class &&
                type.TypeKind != TypeKind.Struct)
            {
                AddUnsupportedDeclaration(
                    type,
                    "Only classes and structs are supported",
                    diagnostics);

                return;
            }

            if (type.IsAbstract || type.IsStatic)
            {
                AddUnsupportedDeclaration(
                    type,
                    "Abstract and static types are not supported",
                    diagnostics);
            }

            if (type.IsGenericType)
            {
                AddUnsupportedDeclaration(
                    type,
                    "Generic types are not supported yet",
                    diagnostics);
            }

            if (type.IsRefLikeType)
            {
                AddUnsupportedDeclaration(
                    type,
                    "Ref-like types are not supported",
                    diagnostics);
            }

            if (type.ContainingType != null)
            {
                AddUnsupportedDeclaration(
                    type,
                    "Nested type declarations are not supported yet",
                    diagnostics);
            }

            bool isFileLocal = type.DeclaringSyntaxReferences
                .Select(reference => reference.GetSyntax())
                .OfType<TypeDeclarationSyntax>()
                .Any(declaration =>
                    declaration.Modifiers.Any(
                        modifier => modifier.ValueText == "file"));

            if (isFileLocal)
            {
                AddUnsupportedDeclaration(
                    type,
                    "File-local types are not supported",
                    diagnostics);
            }

            if (type.TypeKind == TypeKind.Class &&
                type.BaseType != null &&
                type.BaseType.SpecialType != SpecialType.System_Object)
            {
                diagnostics.Add(
                    Diagnostic.Create(
                        GeneratorDiagnostics.UnsupportedInheritance,
                        GetLocation(type),
                        type.ToDisplayString(),
                        type.BaseType.ToDisplayString()));
            }
        }

        private static void ValidateConstructor(
            INamedTypeSymbol type,
            ImmutableArray<Diagnostic>.Builder diagnostics)
        {
            if (type.TypeKind == TypeKind.Struct)
                return;

            bool hasValidConstructor =
                type.InstanceConstructors.Any(constructor =>
                    constructor.Parameters.Length == 0 &&
                    IsAccessible(constructor.DeclaredAccessibility));

            if (!hasValidConstructor)
            {
                diagnostics.Add(
                    Diagnostic.Create(
                        GeneratorDiagnostics.InvalidConstructor,
                        GetLocation(type),
                        type.ToDisplayString()));
            }
        }

        private static void ValidateProperties(
            INamedTypeSymbol type,
            ImmutableArray<Diagnostic>.Builder diagnostics)
        {
            var properties = TypeAnalyzer.GetProperties(type);

            var generator = new SerializationCodeGenerator();

            foreach (var property in properties)
            {
                if (generator.TryValidateType(
                    property.Type,
                    out string error))
                {
                    continue;
                }

                diagnostics.Add(
                    Diagnostic.Create(
                        GeneratorDiagnostics.UnsupportedType,
                        GetLocation(property),
                        property.Name,
                        property.Type.ToDisplayString(),
                        error));
            }
        }

        private static void ValidateRequiredMembers(
            INamedTypeSymbol type,
            ImmutableArray<Diagnostic>.Builder diagnostics)
        {
            var serializableProperties =
                TypeAnalyzer.GetProperties(type);

            foreach (var property in type.GetMembers()
                .OfType<IPropertySymbol>())
            {
                if (!property.IsRequired)
                    continue;

                bool isSerializable = serializableProperties.Any(
                    candidate => SymbolEqualityComparer.Default.Equals(
                        candidate, property));

                if (!isSerializable)
                {
                    diagnostics.Add(
                        Diagnostic.Create(
                            GeneratorDiagnostics.RequiredMemberExcluded,
                            GetLocation(property),
                            property.Name));
                }
            }

            foreach (var field in type.GetMembers()
                .OfType<IFieldSymbol>())
            {
                if (!field.IsRequired)
                    continue;

                diagnostics.Add(
                    Diagnostic.Create(
                        GeneratorDiagnostics.RequiredMemberExcluded,
                        GetLocation(field),
                        field.Name));
            }
        }

        private static bool IsAccessible(Accessibility accessibility)
        {
            return accessibility == Accessibility.Public ||
                   accessibility == Accessibility.Internal ||
                   accessibility == Accessibility.ProtectedOrInternal;
        }

        private static void AddUnsupportedDeclaration(
            INamedTypeSymbol type,
            string reason,
            ImmutableArray<Diagnostic>.Builder diagnostics)
        {
            diagnostics.Add(
                Diagnostic.Create(
                    GeneratorDiagnostics.UnsupportedDeclaration,
                    GetLocation(type),
                    type.ToDisplayString(),
                    reason));
        }

        private static Location GetLocation(ISymbol symbol)
        {
            return symbol.Locations
                .FirstOrDefault(location => location.IsInSource)
                ?? Location.None;
        }
    }
}