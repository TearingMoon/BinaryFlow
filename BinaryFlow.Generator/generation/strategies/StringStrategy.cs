using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class StringStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.SpecialType == SpecialType.System_String;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            string allowsNull = TypeUtilities.AllowsNull(type) ? "true" : "false";

            code.WriteLine(
                $"BinaryValueCodec.WriteString("
                    + $"writer, context, {valueExpression}, {allowsNull});"
            );
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            string method = TypeUtilities.AllowsNull(type)
                ? "ReadNullableString"
                : "ReadRequiredString";

            code.WriteLine(
                $"{targetExpression} = " + $"BinaryValueCodec.{method}(reader, context);"
            );
        }
    }
}
