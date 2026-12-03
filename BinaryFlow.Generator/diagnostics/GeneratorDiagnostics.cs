using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Diagnostics
{
    internal static class GeneratorDiagnostics
    {
        private const string Category = "BinaryFlow";

        public static readonly DiagnosticDescriptor UnsupportedType = new DiagnosticDescriptor(
            id: "BF0001",
            title: "Unsupported serialization type",
            messageFormat: "Property '{0}' uses unsupported type '{1}': {2}",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor InvalidConstructor = new DiagnosticDescriptor(
            id: "BF0003",
            title: "Invalid constructor",
            messageFormat: "Type '{0}' must have an accessible parameterless constructor",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor RequiredMemberExcluded =
            new DiagnosticDescriptor(
                id: "BF0005",
                title: "Required member excluded",
                messageFormat: "Required member '{0}' cannot be deserialized",
                category: Category,
                defaultSeverity: DiagnosticSeverity.Error,
                isEnabledByDefault: true
            );

        public static readonly DiagnosticDescriptor UnsupportedDeclaration =
            new DiagnosticDescriptor(
                id: "BF0006",
                title: "Unsupported type declaration",
                messageFormat: "Type '{0}' is not supported: {1}",
                category: Category,
                defaultSeverity: DiagnosticSeverity.Error,
                isEnabledByDefault: true
            );

        public static readonly DiagnosticDescriptor UnsupportedInheritance =
            new DiagnosticDescriptor(
                id: "BF0007",
                title: "Unsupported inheritance",
                messageFormat: "Type '{0}' inherits from '{1}', but inheritance is not supported yet",
                category: Category,
                defaultSeverity: DiagnosticSeverity.Error,
                isEnabledByDefault: true
            );

        public static readonly DiagnosticDescriptor DuplicateMemberId = new DiagnosticDescriptor(
            id: "BF0002",
            title: "Duplicate member identifier",
            messageFormat: "Member '{0}' uses duplicate identifier '{1}'",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor InvalidMember = new DiagnosticDescriptor(
            id: "BF0004",
            title: "Invalid serializable member",
            messageFormat: "Member '{0}' cannot be serialized or deserialized",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor InvalidMemberId = new DiagnosticDescriptor(
            id: "BF0008",
            title: "Invalid member identifier",
            messageFormat: "Member '{0}' must have a non-negative identifier",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor ConflictingAttributes =
            new DiagnosticDescriptor(
                id: "BF0009",
                title: "Conflicting serialization attributes",
                messageFormat: "Member '{0}' cannot use BinaryMember and BinaryIgnore together",
                category: Category,
                defaultSeverity: DiagnosticSeverity.Error,
                isEnabledByDefault: true
            );

        public static readonly DiagnosticDescriptor InvalidModelDependency =
            new DiagnosticDescriptor(
                id: "BF0010",
                title: "Invalid serialization dependency",
                messageFormat: "Member '{0}' depends on invalid serializable type '{1}'",
                category: Category,
                defaultSeverity: DiagnosticSeverity.Error,
                isEnabledByDefault: true
            );

        public static readonly DiagnosticDescriptor InvalidCustomFormatter =
            new DiagnosticDescriptor(
                id: "BF0011",
                title: "Invalid custom formatter",
                messageFormat: "Invalid custom formatter registration: {0}",
                category: Category,
                defaultSeverity: DiagnosticSeverity.Error,
                isEnabledByDefault: true
            );
    }
}
