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
            string variable = generator.GetVariableName("string");

            builder.AppendLine(
                $"var {variable} = {valueExpression};");

            builder.AppendLine(
                $"writer.Write({variable} != null);");

            builder.AppendLine(
                $"if ({variable} != null)");

            builder.AppendLine("{");
            builder.AppendLine($"writer.Write({variable});");
            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            if (type.NullableAnnotation == NullableAnnotation.NotAnnotated)
            {
                builder.AppendLine(
                    $"{targetExpression} = reader.ReadBoolean() " +
                    "? reader.ReadString() " +
                    ": throw new InvalidDataException(\"Unexpected null string\");");
            }
            else
            {
                builder.AppendLine(
                    $"{targetExpression} = reader.ReadBoolean() " +
                    "? reader.ReadString() : null;");
            }
        }
    }
}