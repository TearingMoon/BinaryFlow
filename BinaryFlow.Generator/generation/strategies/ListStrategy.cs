using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class ListStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType &&
                   namedType.OriginalDefinition.MetadataName == "List`1" &&
                   namedType.ContainingNamespace.ToDisplayString() ==
                       "System.Collections.Generic";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            var listType = (INamedTypeSymbol)type;
            var elementType = listType.TypeArguments[0];

            string list = generator.GetVariableName("list");
            string index = generator.GetVariableName("index");

            builder.AppendLine($"var {list} = {valueExpression};");

            builder.AppendLine($"if ({list} == null)");
            builder.AppendLine("{");

            if (TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine("writer.Write(-1);");
            }
            else
            {
                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null list\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"if ({list}.Count > 1000000)");

            builder.AppendLine(
                "throw new InvalidDataException(\"Invalid list length\");");

            builder.AppendLine($"writer.Write({list}.Count);");

            builder.AppendLine(
                $"for (int {index} = 0; " +
                $"{index} < {list}.Count; {index}++)");

            builder.AppendLine("{");

            generator.GenerateWrite(
                builder,
                elementType,
                $"{list}[{index}]");

            builder.AppendLine("}");
            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            var listType = (INamedTypeSymbol)type;
            var elementType = listType.TypeArguments[0];

            string elementName = TypeUtilities.GetTypeName(elementType);

            string length = generator.GetVariableName("length");
            string list = generator.GetVariableName("list");
            string index = generator.GetVariableName("index");
            string element = generator.GetVariableName("element");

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
                    "throw new InvalidDataException(\"Unexpected null list\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"if ({length} < 0 || {length} > 1000000)");

            builder.AppendLine(
                "throw new InvalidDataException(\"Invalid list length\");");

            builder.AppendLine(
                $"var {list} = new " +
                $"global::System.Collections.Generic.List<{elementName}>({length});");

            builder.AppendLine(
                $"for (int {index} = 0; " +
                $"{index} < {length}; {index}++)");

            builder.AppendLine("{");

            builder.AppendLine($"{elementName} {element};");

            generator.GenerateRead(
                builder,
                elementType,
                element);

            builder.AppendLine($"{list}.Add({element});");

            builder.AppendLine("}");

            builder.AppendLine($"{targetExpression} = {list};");

            builder.AppendLine("}");
        }
    }
}