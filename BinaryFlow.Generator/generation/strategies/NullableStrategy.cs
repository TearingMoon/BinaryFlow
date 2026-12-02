using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class NullableStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType
                && namedType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            var nullableType = (INamedTypeSymbol)type;
            var underlyingType = nullableType.TypeArguments[0];

            string variable = generator.GetVariableName("nullable");

            code.WriteLine($"var {variable} = {valueExpression};");

            code.WriteLine($"writer.Write({variable}.HasValue);");

            code.WriteLine($"if ({variable}.HasValue)");
            code.BeginBlock();

            generator.GenerateWrite(code, underlyingType, $"{variable}.Value");

            code.EndBlock();
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            var nullableType = (INamedTypeSymbol)type;
            var underlyingType = nullableType.TypeArguments[0];

            string variable = generator.GetVariableName("nullable");
            string typeName = TypeUtilities.GetTypeName(underlyingType);

            code.WriteLine("if (context.ReadBoolean(reader))");
            code.BeginBlock();

            code.WriteLine($"{typeName} {variable};");

            generator.GenerateRead(code, underlyingType, variable);

            code.WriteLine($"{targetExpression} = {variable};");

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"{targetExpression} = null;");

            code.EndBlock();
        }
    }
}
