using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BinaryFlow.Generator.Diagnostics;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Analysis
{
    public static class TypeAnalyzer
    {
        private const string MemberAttribute =
            "BinaryFlow.BinaryMemberAttribute";

        private const string IgnoreAttribute =
            "BinaryFlow.BinaryIgnoreAttribute";

        public static SerializableMember[] Analyze(
            INamedTypeSymbol type,
            ImmutableArray<Diagnostic>.Builder diagnostics)
        {
            var symbols = type.GetMembers()
                .Where(symbol =>
                    !symbol.IsImplicitlyDeclared &&
                    (symbol is IPropertySymbol ||
                     symbol is IFieldSymbol))
                .ToArray();

            bool explicitMode = symbols.Any(symbol =>
                GetAttribute(symbol, MemberAttribute) != null);

            var members = new List<SerializableMember>();
            var usedIds = new HashSet<int>();

            foreach (var symbol in symbols)
            {
                var memberAttribute =
                    GetAttribute(symbol, MemberAttribute);

                bool ignored =
                    GetAttribute(symbol, IgnoreAttribute) != null;

                bool required = IsRequired(symbol);

                if (ignored && memberAttribute != null)
                {
                    Report(
                        diagnostics,
                        GeneratorDiagnostics.ConflictingAttributes,
                        symbol,
                        symbol.Name);

                    continue;
                }

                if (ignored ||
                    (explicitMode && memberAttribute == null))
                {
                    if (required)
                    {
                        Report(
                            diagnostics,
                            GeneratorDiagnostics.RequiredMemberExcluded,
                            symbol,
                            symbol.Name);
                    }

                    continue;
                }

                if (!IsSerializable(symbol))
                {
                    if (memberAttribute != null)
                    {
                        Report(
                            diagnostics,
                            GeneratorDiagnostics.InvalidMember,
                            symbol,
                            symbol.Name);
                    }

                    if (required)
                    {
                        Report(
                            diagnostics,
                            GeneratorDiagnostics.RequiredMemberExcluded,
                            symbol,
                            symbol.Name);
                    }

                    continue;
                }

                int? id = null;

                if (memberAttribute != null)
                {
                    if (memberAttribute.ConstructorArguments.Length != 1 ||
                        !(memberAttribute.ConstructorArguments[0].Value
                            is int identifier) ||
                        identifier < 0)
                    {
                        Report(
                            diagnostics,
                            GeneratorDiagnostics.InvalidMemberId,
                            symbol,
                            symbol.Name);

                        continue;
                    }

                    id = identifier;

                    if (!usedIds.Add(identifier))
                    {
                        Report(
                            diagnostics,
                            GeneratorDiagnostics.DuplicateMemberId,
                            symbol,
                            symbol.Name,
                            identifier);

                        continue;
                    }
                }

                ITypeSymbol memberType =
                    symbol is IPropertySymbol property
                        ? property.Type
                        : ((IFieldSymbol)symbol).Type;

                members.Add(
                    new SerializableMember(
                        symbol,
                        memberType,
                        id,
                        required));
            }

            if (explicitMode)
            {
                return members
                    .OrderBy(member => member.Id)
                    .ToArray();
            }

            return members
                .OrderBy(member =>
                    member.Symbol is IPropertySymbol ? 0 : 1)
                .ToArray();
        }

        private static bool IsSerializable(ISymbol symbol)
        {
            if (symbol.IsStatic ||
                symbol.DeclaredAccessibility != Accessibility.Public)
            {
                return false;
            }

            if (symbol is IPropertySymbol property)
            {
                return !property.IsIndexer &&
                       property.GetMethod != null &&
                       property.GetMethod.DeclaredAccessibility ==
                           Accessibility.Public &&
                       property.SetMethod != null &&
                       property.SetMethod.DeclaredAccessibility ==
                           Accessibility.Public;
            }

            if (symbol is IFieldSymbol field)
            {
                return !field.IsConst &&
                       !field.IsReadOnly &&
                       !field.IsFixedSizeBuffer;
            }

            return false;
        }

        private static bool IsRequired(ISymbol symbol)
        {
            if (symbol is IPropertySymbol property)
                return property.IsRequired;

            if (symbol is IFieldSymbol field)
                return field.IsRequired;

            return false;
        }

        private static AttributeData GetAttribute(
            ISymbol symbol,
            string attributeName)
        {
            return symbol.GetAttributes()
                .FirstOrDefault(attribute =>
                    attribute.AttributeClass?.ToDisplayString() ==
                    attributeName);
        }

        private static void Report(
            ImmutableArray<Diagnostic>.Builder diagnostics,
            DiagnosticDescriptor descriptor,
            ISymbol symbol,
            params object[] arguments)
        {
            diagnostics.Add(
                Diagnostic.Create(
                    descriptor,
                    symbol.Locations.FirstOrDefault(
                        location => location.IsInSource)
                        ?? Location.None,
                    arguments));
        }
    }
}