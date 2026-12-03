#nullable enable

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BinaryFlow.Generator.Diagnostics;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Analysis
{
    internal static class ModelDependencyValidator
    {
        public static ImmutableArray<TypeValidationResult> Validate(
            ImmutableArray<TypeValidationResult> results
        )
        {
            var invalidTypes = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);

            var validatedResults = results.ToBuilder();

            foreach (var result in results)
            {
                if (!result.IsValid)
                    invalidTypes.Add(result.Type);
            }

            bool changed;

            do
            {
                changed = false;

                for (int i = 0; i < validatedResults.Count; i++)
                {
                    var result = validatedResults[i];

                    if (!result.IsValid)
                        continue;

                    foreach (var member in result.Members)
                    {
                        var dependency = FindInvalidDependency(member.Type, invalidTypes);

                        if (dependency == null)
                            continue;

                        var diagnostic = Diagnostic.Create(
                            GeneratorDiagnostics.InvalidModelDependency,
                            member.Symbol.Locations.FirstOrDefault(location => location.IsInSource)
                                ?? Location.None,
                            member.Name,
                            dependency.ToDisplayString()
                        );

                        validatedResults[i] = new TypeValidationResult(
                            result.Type,
                            result.Members,
                            result.Diagnostics.Add(diagnostic)
                        );

                        invalidTypes.Add(result.Type);

                        changed = true;

                        break;
                    }
                }
            } while (changed);

            return validatedResults.ToImmutable();
        }

        private static ITypeSymbol? FindInvalidDependency(
            ITypeSymbol type,
            HashSet<ITypeSymbol> invalidTypes
        )
        {
            if (invalidTypes.Contains(type))
                return type;

            if (type is IArrayTypeSymbol arrayType)
            {
                return FindInvalidDependency(arrayType.ElementType, invalidTypes);
            }

            if (type is INamedTypeSymbol namedType)
            {
                foreach (var argument in namedType.TypeArguments)
                {
                    var dependency = FindInvalidDependency(argument, invalidTypes);

                    if (dependency != null)
                        return dependency;
                }
            }

            return null;
        }
    }
}
