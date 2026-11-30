using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class HashSetStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType &&
                   namedType.OriginalDefinition.MetadataName ==
                       "HashSet`1" &&
                   namedType.ContainingNamespace.ToDisplayString() ==
                       "System.Collections.Generic";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            var setType = (INamedTypeSymbol)type;
            var elementType = setType.TypeArguments[0];

            string elementName =
                TypeUtilities.GetTypeName(elementType);

            string set = generator.GetVariableName("set");
            string element = generator.GetVariableName("element");

            builder.AppendLine(
                $"var {set} = {valueExpression};");

            builder.AppendLine($"if ({set} == null)");
            builder.AppendLine("{");

            if (TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine("writer.Write(-1);");
            }
            else
            {
                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null set\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"if (!global::System.Object.ReferenceEquals(" +
                $"{set}.Comparer, " +
                $"global::System.Collections.Generic." +
                $"EqualityComparer<{elementName}>.Default))");

            builder.AppendLine(
                "throw new InvalidDataException(\"Custom set comparers are not supported\");");

            builder.AppendLine(
                $"context.ValidateCollectionLength({set}.Count);");

            builder.AppendLine(
                $"writer.Write({set}.Count);");

            builder.AppendLine(
                $"foreach (var {element} in {set})");

            builder.AppendLine("{");

            generator.GenerateWrite(
                builder,
                elementType,
                element);

            builder.AppendLine("}");
            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            var setType = (INamedTypeSymbol)type;
            var elementType = setType.TypeArguments[0];

            string elementName =
                TypeUtilities.GetTypeName(elementType);

            string length = generator.GetVariableName("length");
            string set = generator.GetVariableName("set");
            string index = generator.GetVariableName("index");
            string element = generator.GetVariableName("element");

            builder.AppendLine(
                $"int {length} = reader.ReadInt32();");

            builder.AppendLine($"if ({length} == -1)");
            builder.AppendLine("{");

            if (TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine(
                    $"{targetExpression} = null;");
            }
            else
            {
                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null set\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"context.ValidateCollectionLength({length});");

            builder.AppendLine(
                $"var {set} = new " +
                $"global::System.Collections.Generic.HashSet<{elementName}>();");

            builder.AppendLine(
                $"for (int {index} = 0; " +
                $"{index} < {length}; {index}++)");

            builder.AppendLine("{");

            builder.AppendLine(
                $"{elementName} {element};");

            generator.GenerateRead(
                builder,
                elementType,
                element);

            builder.AppendLine(
                $"if (!{set}.Add({element}))");

            builder.AppendLine(
                "throw new InvalidDataException(\"Duplicate set element\");");

            builder.AppendLine("}");

            builder.AppendLine(
                $"{targetExpression} = {set};");

            builder.AppendLine("}");
        }
    }
}