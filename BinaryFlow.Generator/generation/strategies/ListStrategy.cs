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

            string allowsNull = TypeUtilities.AllowsNull(type) ? "true" : "false";

            code.WriteLine($"var {list} = {valueExpression};");

            code.WriteLine(
                $"BinaryCollectionCodec.WriteLength("
                    + $"writer, context, {list}?.Count ?? -1, {allowsNull});"
            );

            code.BeginBlock($"if ({list} != null)");

            code.BeginBlock($"for (int {index} = 0; " + $"{index} < {list}.Count; {index}++)");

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
                $"var {list} = new "
                    + $"global::System.Collections.Generic.List<{elementName}>({length});"
            );

            code.BeginBlock($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.WriteLine($"{elementName} {element};");

            generator.GenerateRead(code, elementType, element);

            code.WriteLine($"{list}.Add({element});");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {list};");

            if (allowsNull)
                code.EndBlock();
        }
    }
}
