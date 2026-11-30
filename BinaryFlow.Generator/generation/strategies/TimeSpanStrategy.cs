using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class TimeSpanStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat) ==
                "global::System.TimeSpan";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            builder.AppendLine(
                $"writer.Write(({valueExpression}).Ticks);");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            builder.AppendLine(
                $"{targetExpression} = " +
                "new global::System.TimeSpan(reader.ReadInt64());");
        }
    }
}