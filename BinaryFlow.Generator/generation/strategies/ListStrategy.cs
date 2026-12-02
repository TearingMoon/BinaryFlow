using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class ListStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType
                && namedType.OriginalDefinition.MetadataName == "List`1"
                && namedType.ContainingNamespace.ToDisplayString() == "System.Collections.Generic";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            var listType = (INamedTypeSymbol)type;
            var elementType = listType.TypeArguments[0];

            string list = generator.GetVariableName("list");
            string index = generator.GetVariableName("index");

            code.WriteLine($"var {list} = {valueExpression};");

            code.WriteLine($"if ({list} == null)");
            code.BeginBlock();

            if (TypeUtilities.AllowsNull(type))
            {
                code.WriteLine("writer.Write(-1);");
            }
            else
            {
                code.WriteLine("throw new InvalidDataException(\"Unexpected null list\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"context.ValidateCollectionLength({list}.Count);");

            code.WriteLine($"writer.Write({list}.Count);");

            code.WriteLine($"for (int {index} = 0; " + $"{index} < {list}.Count; {index}++)");

            code.BeginBlock();

            generator.GenerateWrite(code, elementType, $"{list}[{index}]");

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
            var listType = (INamedTypeSymbol)type;
            var elementType = listType.TypeArguments[0];

            string elementName = TypeUtilities.GetTypeName(elementType);

            string length = generator.GetVariableName("length");
            string list = generator.GetVariableName("list");
            string index = generator.GetVariableName("index");
            string element = generator.GetVariableName("element");

            code.WriteLine($"int {length} = reader.ReadInt32();");

            code.WriteLine($"if ({length} == -1)");
            code.BeginBlock();

            if (TypeUtilities.AllowsNull(type))
            {
                code.WriteLine($"{targetExpression} = null;");
            }
            else
            {
                code.WriteLine("throw new InvalidDataException(\"Unexpected null list\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"context.ValidateCollectionLength({length});");

            code.WriteLine(
                $"var {list} = new "
                    + $"global::System.Collections.Generic.List<{elementName}>({length});"
            );

            code.WriteLine($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.BeginBlock();

            code.WriteLine($"{elementName} {element};");

            generator.GenerateRead(code, elementType, element);

            code.WriteLine($"{list}.Add({element});");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {list};");

            code.EndBlock();
        }
    }
}
