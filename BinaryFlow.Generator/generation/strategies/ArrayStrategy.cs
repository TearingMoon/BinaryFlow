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

            code.WriteLine($"var {array} = {valueExpression};");

            code.WriteLine($"if ({array} == null)");
            code.BeginBlock();
            code.WriteLine("writer.Write(-1);");
            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"context.ValidateCollectionLength({array}.Length);");

            code.WriteLine($"writer.Write({array}.Length);");

            code.WriteLine($"for (int {index} = 0; " + $"{index} < {array}.Length; {index}++)");

            code.BeginBlock();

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

            code.WriteLine($"int {length} = reader.ReadInt32();");

            code.WriteLine($"if ({length} == -1)");
            code.BeginBlock();

            if (TypeUtilities.AllowsNull(type))
            {
                code.WriteLine($"{targetExpression} = null;");
            }
            else
            {
                code.WriteLine("throw new InvalidDataException(\"Unexpected null array\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"context.ValidateCollectionLength({length});");

            code.WriteLine($"var {array} = AllocateArray<{elementName}>({length});");

            code.WriteLine($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.BeginBlock();

            generator.GenerateRead(code, arrayType.ElementType, $"{array}[{index}]");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {array};");

            code.EndBlock();
        }
    }
}
