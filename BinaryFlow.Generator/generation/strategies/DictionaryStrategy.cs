using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class DictionaryStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType
                && namedType.OriginalDefinition.MetadataName == "Dictionary`2"
                && namedType.ContainingNamespace.ToDisplayString() == "System.Collections.Generic";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            CodeWriter code,
            ITypeSymbol type,
            string valueExpression
        )
        {
            var dictionaryType = (INamedTypeSymbol)type;

            var keyType = dictionaryType.TypeArguments[0];
            var valueType = dictionaryType.TypeArguments[1];

            string dictionary = generator.GetVariableName("dictionary");
            string pair = generator.GetVariableName("pair");

            string allowsNull = TypeUtilities.AllowsNull(type) ? "true" : "false";

            code.WriteLine($"var {dictionary} = {valueExpression};");

            code.BeginBlock($"if ({dictionary} != null)");

            code.WriteLine($"BinaryCollectionCodec.ValidateComparer({dictionary}.Comparer);");

            code.EndBlock();

            code.WriteLine(
                $"BinaryCollectionCodec.WriteLength("
                    + $"writer, context, {dictionary}?.Count ?? -1, {allowsNull});"
            );

            code.BeginBlock($"if ({dictionary} != null)");

            code.BeginBlock($"foreach (var {pair} in {dictionary})");

            generator.GenerateWrite(code, keyType, $"{pair}.Key");

            generator.GenerateWrite(code, valueType, $"{pair}.Value");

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
            var dictionaryType = (INamedTypeSymbol)type;

            var keyType = dictionaryType.TypeArguments[0];
            var valueType = dictionaryType.TypeArguments[1];

            string keyName = TypeUtilities.GetTypeName(keyType);
            string valueName = TypeUtilities.GetTypeName(valueType);

            string length = generator.GetVariableName("length");
            string dictionary = generator.GetVariableName("dictionary");
            string index = generator.GetVariableName("index");
            string key = generator.GetVariableName("key");
            string value = generator.GetVariableName("value");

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
                $"var {dictionary} = new "
                    + $"global::System.Collections.Generic."
                    + $"Dictionary<{keyName}, {valueName}>({length});"
            );

            code.BeginBlock($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.WriteLine($"{keyName} {key};");
            code.WriteLine($"{valueName} {value};");

            generator.GenerateRead(code, keyType, key);
            generator.GenerateRead(code, valueType, value);

            code.BeginBlock($"if ({dictionary}.ContainsKey({key}))");

            code.WriteLine("throw new InvalidDataException(\"Duplicate dictionary key\");");

            code.EndBlock();

            code.WriteLine($"{dictionary}.Add({key}, {value});");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {dictionary};");

            if (allowsNull)
                code.EndBlock();
        }
    }
}
