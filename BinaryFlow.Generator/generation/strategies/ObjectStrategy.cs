using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class ObjectStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType &&
                   !namedType.IsAbstract &&
                   !namedType.IsStatic &&
                   !namedType.IsGenericType &&
                   (type.TypeKind == TypeKind.Class ||
                    type.TypeKind == TypeKind.Struct) &&
                   type.GetAttributes().Any(attribute =>
                       attribute.AttributeClass?.ToDisplayString() ==
                       "BinaryFlow.BinarySerializableAttribute");
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            string typeName = type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat);

            string formatter =
                $"global::BinaryFlow.FormatterRegistry<{typeName}>.Get()";

            if (type.IsValueType)
            {
                builder.AppendLine(
                    $"{formatter}.Serialize(writer, {valueExpression});");

                return;
            }

            string variable = generator.GetVariableName("object");

            builder.AppendLine($"var {variable} = {valueExpression};");

            if (type.NullableAnnotation == NullableAnnotation.NotAnnotated)
            {
                builder.AppendLine($"if ({variable} == null)");

                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null object\");");
            }

            builder.AppendLine($"writer.Write({variable} != null);");

            builder.AppendLine($"if ({variable} != null)");
            builder.AppendLine("{");

            builder.AppendLine(
                $"{formatter}.Serialize(writer, {variable});");

            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            string typeName = type.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat);

            string formatter =
                $"global::BinaryFlow.FormatterRegistry<{typeName}>.Get()";

            if (type.IsValueType)
            {
                builder.AppendLine(
                    $"{targetExpression} = {formatter}.Deserialize(reader);");

                return;
            }

            string nullExpression =
                type.NullableAnnotation == NullableAnnotation.NotAnnotated
                    ? "throw new InvalidDataException(\"Unexpected null object\")"
                    : "null";

            builder.AppendLine(
                $"{targetExpression} = reader.ReadBoolean() " +
                $"? {formatter}.Deserialize(reader) " +
                $": {nullExpression};");
        }
    }
}