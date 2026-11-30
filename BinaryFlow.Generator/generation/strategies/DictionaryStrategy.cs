using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class DictionaryStrategy : ISerializationStrategy
    {
        public bool CanHandle(ITypeSymbol type)
        {
            return type is INamedTypeSymbol namedType &&
                   namedType.OriginalDefinition.MetadataName ==
                       "Dictionary`2" &&
                   namedType.ContainingNamespace.ToDisplayString() ==
                       "System.Collections.Generic";
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            var dictionaryType = (INamedTypeSymbol)type;

            var keyType = dictionaryType.TypeArguments[0];
            var valueType = dictionaryType.TypeArguments[1];

            string dictionary = generator.GetVariableName("dictionary");
            string entry = generator.GetVariableName("entry");

            builder.AppendLine(
                $"var {dictionary} = {valueExpression};");

            builder.AppendLine($"if ({dictionary} == null)");
            builder.AppendLine("{");

            if (TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine("writer.Write(-1);");
            }
            else
            {
                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null dictionary\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            string keyName = TypeUtilities.GetTypeName(keyType);

            builder.AppendLine(
                $"if (!global::System.Object.ReferenceEquals(" +
                $"{dictionary}.Comparer, " +
                $"global::System.Collections.Generic." +
                $"EqualityComparer<{keyName}>.Default))");

            builder.AppendLine(
                "throw new InvalidDataException(\"Custom dictionary comparers are not supported\");");

            builder.AppendLine(
                $"context.ValidateCollectionLength({dictionary}.Count);");

            builder.AppendLine(
                $"writer.Write({dictionary}.Count);");

            builder.AppendLine(
                $"foreach (var {entry} in {dictionary})");

            builder.AppendLine("{");

            generator.GenerateWrite(
                builder,
                keyType,
                $"{entry}.Key");

            generator.GenerateWrite(
                builder,
                valueType,
                $"{entry}.Value");

            builder.AppendLine("}");
            builder.AppendLine("}");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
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

            builder.AppendLine($"int {length} = reader.ReadInt32();");

            builder.AppendLine($"if ({length} == -1)");
            builder.AppendLine("{");

            if (TypeUtilities.AllowsNull(type))
            {
                builder.AppendLine($"{targetExpression} = null;");
            }
            else
            {
                builder.AppendLine(
                    "throw new InvalidDataException(\"Unexpected null dictionary\");");
            }

            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");

            builder.AppendLine(
                $"context.ValidateCollectionLength({length});");

            builder.AppendLine(
                $"var {dictionary} = new " +
                $"global::System.Collections.Generic.Dictionary" +
                $"<{keyName}, {valueName}>({length});");

            builder.AppendLine(
                $"for (int {index} = 0; " +
                $"{index} < {length}; {index}++)");

            builder.AppendLine("{");

            builder.AppendLine($"{keyName} {key};");
            builder.AppendLine($"{valueName} {value};");

            generator.GenerateRead(
                builder,
                keyType,
                key);

            generator.GenerateRead(
                builder,
                valueType,
                value);

            if (keyType.IsReferenceType)
            {
                builder.AppendLine($"if ({key} == null)");

                builder.AppendLine(
                    "throw new InvalidDataException(\"Null dictionary key\");");
            }

            builder.AppendLine(
                $"if ({dictionary}.ContainsKey({key}))");

            builder.AppendLine(
                "throw new InvalidDataException(\"Duplicate dictionary key\");");

            builder.AppendLine(
                $"{dictionary}.Add({key}, {value});");

            builder.AppendLine("}");

            builder.AppendLine($"{targetExpression} = {dictionary};");

            builder.AppendLine("}");
        }
    }
}