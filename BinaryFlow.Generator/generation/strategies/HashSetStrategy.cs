using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class HashSetStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType
                && namedType.OriginalDefinition.MetadataName == "HashSet`1"
                && namedType.ContainingNamespace.ToDisplayString() == "System.Collections.Generic";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            var setType = (INamedTypeSymbol)type;
            var elementType = setType.TypeArguments[0];

            string elementName = TypeUtilities.GetTypeName(elementType);

            string set = generator.GetVariableName("set");
            string element = generator.GetVariableName("element");

            code.WriteLine($"var {set} = {valueExpression};");

            code.WriteLine($"if ({set} == null)");
            code.BeginBlock();

            if (TypeUtilities.AllowsNull(type))
            {
                code.WriteLine("writer.Write(-1);");
            }
            else
            {
                code.WriteLine("throw new InvalidDataException(\"Unexpected null set\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine(
                $"if (!global::System.Object.ReferenceEquals("
                    + $"{set}.Comparer, "
                    + $"global::System.Collections.Generic."
                    + $"EqualityComparer<{elementName}>.Default))"
            );

            code.WriteLine(
                "throw new InvalidDataException(\"Custom set comparers are not supported\");"
            );

            code.WriteLine($"context.ValidateCollectionLength({set}.Count);");

            code.WriteLine($"writer.Write({set}.Count);");

            code.WriteLine($"foreach (var {element} in {set})");

            code.BeginBlock();

            generator.GenerateWrite(code, elementType, element);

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
            var setType = (INamedTypeSymbol)type;
            var elementType = setType.TypeArguments[0];

            string elementName = TypeUtilities.GetTypeName(elementType);

            string length = generator.GetVariableName("length");
            string set = generator.GetVariableName("set");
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
                code.WriteLine("throw new InvalidDataException(\"Unexpected null set\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"context.ValidateCollectionLength({length});");

            code.WriteLine(
                $"var {set} = new "
                    + $"global::System.Collections.Generic.HashSet<{elementName}>();"
            );

            code.WriteLine($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.BeginBlock();

            code.WriteLine($"{elementName} {element};");

            generator.GenerateRead(code, elementType, element);

            code.WriteLine($"if (!{set}.Add({element}))");

            code.WriteLine("throw new InvalidDataException(\"Duplicate set element\");");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {set};");

            code.EndBlock();
        }
    }
}
