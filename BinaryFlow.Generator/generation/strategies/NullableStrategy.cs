using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class NullableStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType &&
                   namedType.OriginalDefinition.SpecialType ==
                       SpecialType.System_Nullable_T;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            var nullableType = (INamedTypeSymbol)type;
            var underlyingType = nullableType.TypeArguments[0];

            string variable = generator.GetVariableName("nullable");

            builder.AppendLine(
                $"var {variable} = {valueExpression};");

            builder.AppendLine(
                $"writer.Write({variable}.HasValue);");

            builder.AppendLine($"if ({variable}.HasValue)");
            builder.AppendLine("{");

            generator.GenerateWrite(
                builder,
                underlyingType,
                $"{variable}.Value");

            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            var nullableType = (INamedTypeSymbol)type;
            var underlyingType = nullableType.TypeArguments[0];

            string variable = generator.GetVariableName("nullable");
            string typeName = TypeUtilities.GetTypeName(underlyingType);

            builder.AppendLine("if (context.ReadBoolean(reader))");
            builder.AppendLine("{");

            builder.AppendLine($"{typeName} {variable};");

            generator.GenerateRead(
                builder,
                underlyingType,
                variable);

            builder.AppendLine(
                $"{targetExpression} = {variable};");

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine($"{targetExpression} = null;");

            builder.AppendLine("}");
        }
    }
}