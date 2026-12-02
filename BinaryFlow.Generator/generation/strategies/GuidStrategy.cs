using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class GuidStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
                == "global::System.Guid";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            code.WriteLine(
                $"global::BinaryFlow.BinaryValueCodec.WriteGuid(" + $"writer, {valueExpression});"
            );
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            code.WriteLine(
                $"{targetExpression} = " + "global::BinaryFlow.BinaryValueCodec.ReadGuid(reader);"
            );
        }
    }
}
