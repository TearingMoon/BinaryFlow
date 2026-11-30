using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Analysis
{
    public sealed class SerializableMember
    {
        public ISymbol Symbol { get; }

        public ITypeSymbol Type { get; }

        public string Name => Symbol.Name;

        public int? Id { get; }

        public bool IsRequired { get; }

        public SerializableMember(
            ISymbol symbol,
            ITypeSymbol type,
            int? id,
            bool isRequired)
        {
            Symbol = symbol;
            Type = type;
            Id = id;
            IsRequired = isRequired;
        }
    }
}