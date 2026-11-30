using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Analysis
{
    internal sealed class TypeValidationResult
    {
        public INamedTypeSymbol Type { get; }

        public ImmutableArray<Diagnostic> Diagnostics { get; }

        public bool IsValid =>
            !Diagnostics.Any(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error);

        public TypeValidationResult(
            INamedTypeSymbol type,
            ImmutableArray<Diagnostic> diagnostics)
        {
            Type = type;
            Diagnostics = diagnostics;
        }
    }
}