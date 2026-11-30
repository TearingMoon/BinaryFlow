using System.Text;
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
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            string variable =
                generator.GetVariableName("string");

            builder.AppendLine(
                $"var {variable} = {valueExpression};");

            if (!TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine(
                    $"if ({variable} == null)");

                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null string\");");
            }

            builder.AppendLine(
                $"writer.Write({variable} != null);");

            builder.AppendLine(
                $"if ({variable} != null)");

            builder.AppendLine("{");

            builder.AppendLine(
                $"context.WriteString(writer, {variable});");

            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            string nullExpression =
                TypeUtilities.AllowsNull(type)
                    ? "null"
                    : "throw new InvalidDataException(\"Unexpected null string\")";

            builder.AppendLine(
                $"{targetExpression} = context.ReadBoolean(reader) " +
                $"? context.ReadString(reader) : {nullExpression};");
        }
    }
}