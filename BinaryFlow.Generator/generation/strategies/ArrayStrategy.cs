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
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            var arrayType = (IArrayTypeSymbol)type;

            string array = generator.GetVariableName("array");
            string index = generator.GetVariableName("index");

            string allowsNull = TypeUtilities.AllowsNull(type) ? "true" : "false";

            code.WriteLine($"var {array} = {valueExpression};");

            code.WriteLine(
                $"BinaryCollectionCodec.WriteLength("
                    + $"writer, context, {array}?.Length ?? -1, {allowsNull});"
            );

            code.BeginBlock($"if ({array} != null)");

            code.BeginBlock($"for (int {index} = 0; " + $"{index} < {array}.Length; {index}++)");

            generator.GenerateWrite(code, arrayType.ElementType, $"{array}[{index}]");

            code.EndBlock();
            code.EndBlock();
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            var arrayType = (IArrayTypeSymbol)type;

            string length = generator.GetVariableName("length");
            string array = generator.GetVariableName("array");
            string index = generator.GetVariableName("index");

            string elementName = TypeUtilities.GetTypeName(arrayType.ElementType);

            bool allowsNull = TypeUtilities.AllowsNull(type);

            code.WriteLine(
                $"int {length} = BinaryCollectionCodec.ReadLength("
                    + $"reader, context, {(allowsNull ? "true" : "false")});"
            );

            if (allowsNull)
            {
                code.BeginBlock($"if ({length} == BinaryCollectionCodec.NullLength)");

                code.WriteLine($"{targetExpression} = null;");

                code.EndBlock();

                code.BeginBlock("else");
            }

            code.WriteLine($"var {array} = AllocateArray<{elementName}>({length});");

            code.BeginBlock($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            generator.GenerateRead(code, arrayType.ElementType, $"{array}[{index}]");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {array};");

            if (allowsNull)
                code.EndBlock();
        }
    }
}
