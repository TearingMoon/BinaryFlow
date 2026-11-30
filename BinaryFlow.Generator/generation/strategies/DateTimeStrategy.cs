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
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            builder.AppendLine(
                $"global::BinaryFlow.BinaryValueCodec.WriteDateTime(" +
                $"writer, {valueExpression});");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            builder.AppendLine(
                $"{targetExpression} = " +
                $"global::BinaryFlow.BinaryValueCodec.ReadDateTime(reader);");
        }
    }
}