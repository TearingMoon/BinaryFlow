using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class StringStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type.SpecialType == SpecialType.System_String;
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            string variable = generator.GetVariableName("string");

            code.WriteLine($"var {variable} = {valueExpression};");

            if (!TypeUtilities.AllowsNull(type))
            {
                code.WriteLine($"if ({variable} == null)");

                code.WriteLine("throw new InvalidDataException(\"Unexpected null string\");");
            }

            code.WriteLine($"writer.Write({variable} != null);");

            code.WriteLine($"if ({variable} != null)");

            code.BeginBlock();

            code.WriteLine($"context.WriteString(writer, {variable});");

            code.EndBlock();
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string targetExpression
        )
        {
            string nullExpression = TypeUtilities.AllowsNull(type)
                ? "null"
                : "throw new InvalidDataException(\"Unexpected null string\")";

            code.WriteLine(
                $"{targetExpression} = context.ReadBoolean(reader) "
                    + $"? context.ReadString(reader) : {nullExpression};"
            );
        }
    }
}
