using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class DateTimeStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.SpecialType == SpecialType.System_DateTime;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            code.WriteLine(
                $"global::BinaryFlow.BinaryValueCodec.WriteDateTime("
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
                    + $"global::BinaryFlow.BinaryValueCodec.ReadDateTime(reader);"
            );
        }
    }
}
