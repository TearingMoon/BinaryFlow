using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class ArrayStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is IArrayTypeSymbol array && array.IsSZArray;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            var arrayType = (IArrayTypeSymbol)type;

            string array = generator.GetVariableName("array");
            string index = generator.GetVariableName("index");

            builder.AppendLine(
                $"var {array} = {valueExpression};");

            builder.AppendLine($"if ({array} == null)");
            builder.AppendLine("{");
            builder.AppendLine("writer.Write(-1);");
            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"writer.Write({array}.Length);");

            builder.AppendLine(
                $"for (int {index} = 0; " +
                $"{index} < {array}.Length; {index}++)");

            builder.AppendLine("{");

            generator.GenerateWrite(
                builder,
                arrayType.ElementType,
                $"{array}[{index}]");

            builder.AppendLine("}");
            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            var arrayType = (IArrayTypeSymbol)type;

            string length = generator.GetVariableName("length");
            string array = generator.GetVariableName("array");
            string index = generator.GetVariableName("index");

            string elementName = TypeUtilities.GetTypeName(
                arrayType.ElementType);

            builder.AppendLine($"int {length} = reader.ReadInt32();");

            builder.AppendLine($"if ({length} == -1)");
            builder.AppendLine("{");

            if (TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine($"{targetExpression} = null;");
            }
            else
            {
                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null array\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"if ({length} < 0 || {length} > 1000000)");

            builder.AppendLine(
                "throw new InvalidDataException(\"Invalid array length\");");

            builder.AppendLine(
                $"var {array} = AllocateArray<{elementName}>({length});");

            builder.AppendLine(
                $"for (int {index} = 0; " +
                $"{index} < {length}; {index}++)");

            builder.AppendLine("{");

            generator.GenerateRead(
                builder,
                arrayType.ElementType,
                $"{array}[{index}]");

            builder.AppendLine("}");

            builder.AppendLine($"{targetExpression} = {array};");

            builder.AppendLine("}");
        }
    }
}