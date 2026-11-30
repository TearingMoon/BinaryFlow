using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Analysis
{
    internal sealed class TypeValidationResult
    {
        public INamedTypeSymbol Type { get; }

        public ImmutableArray<SerializableMember> Members { get; }

        public ImmutableArray<Diagnostic> Diagnostics { get; }

        public bool IsValid =>
            !Diagnostics.Any(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error);

        public TypeValidationResult(
            INamedTypeSymbol type,
            ImmutableArray<SerializableMember> members,
            ImmutableArray<Diagnostic> diagnostics)
        {
            Type = type;
            Members = members;
            Diagnostics = diagnostics;
        }
    }
}