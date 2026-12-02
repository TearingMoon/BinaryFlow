using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class EnumStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.TypeKind == TypeKind.Enum;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            var enumType = (INamedTypeSymbol)type;
            var underlyingType = enumType.EnumUnderlyingType;

            string typeName = underlyingType.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat
            );

            generator.GenerateWrite(code, underlyingType, $"({typeName})({valueExpression})");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            var enumType = (INamedTypeSymbol)type;
            var underlyingType = enumType.EnumUnderlyingType;

            string variable = generator.GetVariableName("enum");

            string underlyingName = underlyingType.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat
            );

            string enumName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            code.WriteLine($"{underlyingName} {variable};");

            generator.GenerateRead(code, underlyingType, variable);

            code.WriteLine($"{targetExpression} = ({enumName}){variable};");
        }
    }
}
