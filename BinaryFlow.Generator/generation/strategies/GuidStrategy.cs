using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class GuidStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat) ==
                "global::System.Guid";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            builder.AppendLine(
                $"global::BinaryFlow.BinaryValueCodec.WriteGuid(" +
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
                "global::BinaryFlow.BinaryValueCodec.ReadGuid(reader);");
        }
    }
}