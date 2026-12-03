using System;
using System.Collections.Immutable;
using System.Text;
using BinaryFlow.Generator.Generation.Strategies;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation
{
    public sealed class SerializationCodeGenerator
    {
        private readonly ISerializationStrategy[] strategies;
        private int variableCounter;

        public SerializationCodeGenerator(ImmutableArray<INamedTypeSymbol> customTypes = default)
        {
            strategies = new ISerializationStrategy[]
            {
                new PrimitiveStrategy(),
                new StringStrategy(),
                new EnumStrategy(),
                new DateTimeStrategy(),
                new DateTimeOffsetStrategy(),
                new TimeSpanStrategy(),
                new GuidStrategy(),
                new NullableStrategy(),
                new ArrayStrategy(),
                new ListStrategy(),
                new DictionaryStrategy(),
                new HashSetStrategy(),
                new ObjectStrategy(customTypes),
            };
        }

        private ISerializationStrategy Resolve(ITypeSymbol type)
        {
            foreach (var strategy in strategies)
            {
                if (strategy.CanHandle(type))
                    return strategy;
            }

            throw new NotSupportedException($"Unsupported type: {type.ToDisplayString()}");
        }

        public void GenerateWrite(CodeWriter code, ITypeSymbol type, string valueExpression)
        {
            int initialIndentation = code.IndentationLevel;
            var strategy = Resolve(type);
            strategy.GenerateWrite(this, code, type, valueExpression);

            if (code.IndentationLevel != initialIndentation)
            {
                throw new InvalidOperationException(
                    $"{strategy.GetType().Name}.GenerateWrite "
                        + $"produced unbalanced code blocks for type '{type}'. "
                        + $"Expected indentation: {initialIndentation}, "
                        + $"actual: {code.IndentationLevel}."
                );
            }
        }

        public void GenerateRead(CodeWriter code, ITypeSymbol type, string targetExpression)
        {
            int initialIndentation = code.IndentationLevel;
            var strategy = Resolve(type);
            strategy.GenerateRead(this, code, type, targetExpression);

            if (code.IndentationLevel != initialIndentation)
            {
                throw new InvalidOperationException(
                    $"{strategy.GetType().Name}.GenerateRead "
                        + $"produced unbalanced code blocks for type '{type}'. "
                        + $"Expected indentation: {initialIndentation}, "
                        + $"actual: {code.IndentationLevel}."
                );
            }
        }

        public string GetVariableName(string prefix)
        {
            return $"__{prefix}_{variableCounter++}";
        }

        public bool TryValidateType(ITypeSymbol type, out string error)
        {
            var code = new CodeWriter(new StringBuilder());

            try
            {
                GenerateWrite(code, type, "__testValue");
                GenerateRead(code, type, "__testTarget");

                error = string.Empty;

                return true;
            }
            catch (NotSupportedException exception)
            {
                error = exception.Message;

                return false;
            }
        }
    }
}
