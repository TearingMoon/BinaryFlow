using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class ObjectStrategy : ISerializationStrategy
    {
        private readonly ImmutableArray<INamedTypeSymbol> customTypes;

        public ObjectStrategy(ImmutableArray<INamedTypeSymbol> customTypes = default)
        {
            this.customTypes = customTypes;
        }

        public bool CanHandle(ITypeSymbol type)
        {
            if (
                !customTypes.IsDefaultOrEmpty
                && customTypes.Any(customType =>
                    SymbolEqualityComparer.Default.Equals(customType, type)
                )
            )
            {
                return true;
            }

            return type is INamedTypeSymbol namedType
                && !namedType.IsAbstract
                && !namedType.IsStatic
                && !namedType.IsGenericType
                && (type.TypeKind == TypeKind.Class || type.TypeKind == TypeKind.Struct)
                && type.GetAttributes()
                    .Any(attribute =>
                        attribute.AttributeClass?.ToDisplayString()
                        == "BinaryFlow.BinarySerializableAttribute"
                    );
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            string typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            if (type.IsValueType)
            {
                code.WriteLine(
                    $"context.WriteObject<{typeName}>" + $"(writer, {valueExpression});"
                );

                return;
            }

            string variable = generator.GetVariableName("object");

            code.WriteLine($"var {variable} = {valueExpression};");

            if (!TypeUtilities.AllowsNull(type))
            {
                code.WriteLine($"if ({variable} == null)");

                code.WriteLine("throw new InvalidDataException(\"Unexpected null object\");");
            }

            code.WriteLine($"writer.Write({variable} != null);");

            code.WriteLine($"if ({variable} != null)");
            code.BeginBlock();

            code.WriteLine($"context.WriteObject<{typeName}>" + $"(writer, {variable});");

            code.EndBlock();
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            string typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            string readExpression = $"context.ReadObject<{typeName}>(reader)";

            if (type.IsValueType)
            {
                code.WriteLine($"{targetExpression} = {readExpression};");

                return;
            }

            string nullExpression = TypeUtilities.AllowsNull(type)
                ? "null"
                : "throw new InvalidDataException(\"Unexpected null object\")";

            code.WriteLine(
                $"{targetExpression} = context.ReadBoolean(reader) "
                    + $"? {readExpression} : {nullExpression};"
            );
        }
    }
}
