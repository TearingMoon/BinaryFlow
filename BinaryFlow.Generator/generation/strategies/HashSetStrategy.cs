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

            string set = generator.GetVariableName("set");
            string element = generator.GetVariableName("element");

            string allowsNull = TypeUtilities.AllowsNull(type) ? "true" : "false";

            code.WriteLine($"var {set} = {valueExpression};");

            code.BeginBlock($"if ({set} != null)");

            code.WriteLine($"BinaryCollectionCodec.ValidateComparer({set}.Comparer);");

            code.EndBlock();

            code.WriteLine(
                $"BinaryCollectionCodec.WriteLength("
                    + $"writer, context, {set}?.Count ?? -1, {allowsNull});"
            );

            code.BeginBlock($"if ({set} != null)");

            code.BeginBlock($"foreach (var {element} in {set})");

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

            code.WriteLine(
                $"var {set} = new "
                    + $"global::System.Collections.Generic.HashSet<{elementName}>();"
            );

            code.BeginBlock($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.WriteLine($"{elementName} {element};");

            generator.GenerateRead(code, elementType, element);

            code.BeginBlock($"if (!{set}.Add({element}))");

            code.WriteLine("throw new InvalidDataException(\"Duplicate HashSet element\");");

            code.EndBlock();
            code.EndBlock();

            code.WriteLine($"{targetExpression} = {set};");

            if (allowsNull)
                code.EndBlock();
        }
    }
}
