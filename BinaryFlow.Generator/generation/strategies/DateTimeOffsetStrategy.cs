using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class DateTimeOffsetStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
                == "global::System.DateTimeOffset";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            code.WriteLine(
                $"global::BinaryFlow.BinaryValueCodec.WriteDateTimeOffset("
                    + $"writer, {valueExpression});"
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
                $"{targetExpression} = "
                    + $"global::BinaryFlow.BinaryValueCodec.ReadDateTimeOffset(reader);"
            );
        }
    }
}
