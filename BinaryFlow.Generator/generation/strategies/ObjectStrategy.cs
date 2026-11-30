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

            if (type.IsValueType)
            {
                builder.AppendLine(
                    $"context.WriteObject<{typeName}>" +
                    $"(writer, {valueExpression});");

                return;
            }

            string variable =
                generator.GetVariableName("object");

            builder.AppendLine(
                $"var {variable} = {valueExpression};");

            if (!TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine($"if ({variable} == null)");

                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null object\");");
            }

            builder.AppendLine(
                $"writer.Write({variable} != null);");

            builder.AppendLine($"if ({variable} != null)");
            builder.AppendLine("{");

            builder.AppendLine(
                $"context.WriteObject<{typeName}>" +
                $"(writer, {variable});");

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

            string readExpression =
                $"context.ReadObject<{typeName}>(reader)";

            if (type.IsValueType)
            {
                builder.AppendLine(
                    $"{targetExpression} = {readExpression};");

                return;
            }

            string nullExpression =
                TypeUtilities.AllowsNull(type)
                    ? "null"
                    : "throw new InvalidDataException(\"Unexpected null object\")";

            builder.AppendLine(
                $"{targetExpression} = context.ReadBoolean(reader) " +
                $"? {readExpression} : {nullExpression};");
        }
    }
}