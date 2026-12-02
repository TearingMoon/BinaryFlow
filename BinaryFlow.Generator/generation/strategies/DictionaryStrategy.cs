using System.Text;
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
            string entry = generator.GetVariableName("entry");

            code.WriteLine($"var {dictionary} = {valueExpression};");

            code.WriteLine($"if ({dictionary} == null)");
            code.BeginBlock();

            if (TypeUtilities.AllowsNull(type))
            {
                code.WriteLine("writer.Write(-1);");
            }
            else
            {
                code.WriteLine("throw new InvalidDataException(\"Unexpected null dictionary\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            string keyName = TypeUtilities.GetTypeName(keyType);

            code.WriteLine(
                $"if (!global::System.Object.ReferenceEquals("
                    + $"{dictionary}.Comparer, "
                    + $"global::System.Collections.Generic."
                    + $"EqualityComparer<{keyName}>.Default))"
            );

            code.WriteLine(
                "throw new InvalidDataException(\"Custom dictionary comparers are not supported\");"
            );

            code.WriteLine($"context.ValidateCollectionLength({dictionary}.Count);");

            code.WriteLine($"writer.Write({dictionary}.Count);");

            code.WriteLine($"foreach (var {entry} in {dictionary})");

            code.BeginBlock();

            generator.GenerateWrite(code, keyType, $"{entry}.Key");

            generator.GenerateWrite(code, valueType, $"{entry}.Value");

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

            string dictionary = generator.GetVariableName("dictionary");
            string length = generator.GetVariableName("length");
            string index = generator.GetVariableName("index");
            string key = generator.GetVariableName("key");
            string value = generator.GetVariableName("value");

            code.WriteLine($"int {length} = reader.ReadInt32();");

            code.WriteLine($"if ({length} == -1)");
            code.BeginBlock();

            if (TypeUtilities.AllowsNull(type))
            {
                code.WriteLine($"{targetExpression} = null;");
            }
            else
            {
                code.WriteLine("throw new InvalidDataException(\"Unexpected null dictionary\");");
            }

            code.EndBlock();
            code.WriteLine("else");
            code.BeginBlock();

            code.WriteLine($"context.ValidateCollectionLength({length});");

            code.WriteLine(
                $"var {dictionary} = new "
                    + $"global::System.Collections.Generic.Dictionary"
                    + $"<{keyName}, {valueName}>({length});"
            );

            code.WriteLine($"for (int {index} = 0; " + $"{index} < {length}; {index}++)");

            code.BeginBlock();

            code.WriteLine($"{keyName} {key};");
            code.WriteLine($"{valueName} {value};");

            generator.GenerateRead(code, keyType, key);

            generator.GenerateRead(code, valueType, value);

            if (keyType.IsReferenceType)
            {
                code.WriteLine($"if ({key} == null)");

                code.WriteLine("throw new InvalidDataException(\"Null dictionary key\");");
            }

            code.WriteLine($"if ({dictionary}.ContainsKey({key}))");

            code.WriteLine("throw new InvalidDataException(\"Duplicate dictionary key\");");

            code.WriteLine($"{dictionary}.Add({key}, {value});");

            code.EndBlock();

            code.WriteLine($"{targetExpression} = {dictionary};");

            code.EndBlock();
        }
    }
}
