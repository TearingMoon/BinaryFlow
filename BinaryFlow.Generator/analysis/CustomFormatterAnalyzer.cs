using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BinaryFlow.Generator.Diagnostics;
using BinaryFlow.Generator.Generation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BinaryFlow.Generator.Analysis
{
    internal static class CustomFormatterAnalyzer
    {
        public static (
            ImmutableArray<(INamedTypeSymbol Target, INamedTypeSymbol Formatter)> Registrations,
            ImmutableArray<Diagnostic> Diagnostics
        ) Analyze(Compilation compilation)
        {
            var registrations = ImmutableArray.CreateBuilder<(
                INamedTypeSymbol Target,
                INamedTypeSymbol Formatter
            )>();

            var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();

            var registeredTypes = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);

            var formatterInterface = compilation.GetTypeByMetadataName(
                "BinaryFlow.IBinaryFormatter`1"
            );

            var attributeType = compilation.GetTypeByMetadataName(
                "BinaryFlow.BinaryFormatterAttribute"
            );

            if (formatterInterface == null || attributeType == null)
            {
                return (registrations.ToImmutable(), diagnostics.ToImmutable());
            }

            var generator = new SerializationCodeGenerator();

            foreach (var attribute in compilation.Assembly.GetAttributes())
            {
                if (!SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, attributeType))
                {
                    continue;
                }

                string error;

                if (
                    attribute.ConstructorArguments.Length != 2
                    || !(attribute.ConstructorArguments[0].Value is INamedTypeSymbol target)
                    || !(attribute.ConstructorArguments[1].Value is INamedTypeSymbol formatter)
                )
                {
                    error = "Expected a target type and a formatter type";
                }
                else if (
                    !IsValidTarget(target)
                    || !compilation.IsSymbolAccessibleWithin(target, compilation.Assembly)
                )
                {
                    error = $"Unsupported target type '{target}'";
                }
                else if (
                    generator.TryValidateType(target, out _)
                    || target
                        .GetAttributes()
                        .Any(a =>
                            a.AttributeClass?.ToDisplayString()
                            == "BinaryFlow.BinarySerializableAttribute"
                        )
                )
                {
                    error = $"Type '{target}' already has serialization support";
                }
                else if (!IsValidFormatter(formatter, compilation))
                {
                    error = $"Type '{formatter}' cannot be instantiated";
                }
                else if (
                    !formatter.AllInterfaces.Any(i =>
                        SymbolEqualityComparer.Default.Equals(
                            i,
                            formatterInterface.Construct(target)
                        )
                    )
                )
                {
                    error = $"Type '{formatter}' must implement " + $"IBinaryFormatter<{target}>";
                }
                else if (!registeredTypes.Add(target))
                {
                    error = $"Multiple formatters registered for '{target}'";
                }
                else
                {
                    registrations.Add((target, formatter));
                    continue;
                }

                diagnostics.Add(
                    Diagnostic.Create(
                        GeneratorDiagnostics.InvalidCustomFormatter,
                        attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation()
                            ?? Location.None,
                        error
                    )
                );
            }

            return (registrations.ToImmutable(), diagnostics.ToImmutable());
        }

        private static bool IsValidTarget(INamedTypeSymbol type)
        {
            return (type.TypeKind == TypeKind.Class || type.TypeKind == TypeKind.Struct)
                && !type.IsAbstract
                && !type.IsStatic
                && !type.IsGenericType
                && !type.IsRefLikeType
                && type.ContainingType == null
                && !IsFileLocal(type);
        }

        private static bool IsValidFormatter(INamedTypeSymbol formatter, Compilation compilation)
        {
            if (
                formatter.TypeKind != TypeKind.Class
                || formatter.IsAbstract
                || formatter.IsStatic
                || formatter.IsGenericType
                || formatter.ContainingType != null
                || IsFileLocal(formatter)
            )
            {
                return false;
            }

            if (!compilation.IsSymbolAccessibleWithin(formatter, compilation.Assembly))
            {
                return false;
            }

            for (var current = formatter; current != null; current = current.BaseType)
            {
                if (
                    current
                        .GetMembers()
                        .Any(member =>
                            (member is IPropertySymbol property && property.IsRequired)
                            || (member is IFieldSymbol field && field.IsRequired)
                        )
                )
                {
                    return false;
                }
            }

            return formatter.InstanceConstructors.Any(constructor =>
                constructor.Parameters.Length == 0
                && compilation.IsSymbolAccessibleWithin(constructor, compilation.Assembly)
            );
        }

        private static bool IsFileLocal(INamedTypeSymbol type)
        {
            return type
                .DeclaringSyntaxReferences.Select(reference => reference.GetSyntax())
                .OfType<TypeDeclarationSyntax>()
                .Any(declaration =>
                    declaration.Modifiers.Any(modifier => modifier.ValueText == "file")
                );
        }
    }
}
