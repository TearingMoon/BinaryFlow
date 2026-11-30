using System;
using System.Text;
using Microsoft.CodeAnalysis;
using BinaryFlow.Generator.Generation.Strategies;

namespace BinaryFlow.Generator.Generation
{
    public sealed class SerializationCodeGenerator
    {
        private readonly ISerializationStrategy[] strategies;
        private int variableCounter;

        public SerializationCodeGenerator()
        {
            strategies = new ISerializationStrategy[]
            {
                new PrimitiveStrategy(),
                new StringStrategy(),
                new EnumStrategy(),
                new NullableStrategy(),
                new ArrayStrategy(),
                new ListStrategy(),
                new DictionaryStrategy(),
                new ObjectStrategy()
            };
        }

        private ISerializationStrategy Resolve(ITypeSymbol type)
        {
            foreach (var strategy in strategies)
            {
                if (strategy.CanHandle(type))
                    return strategy;
            }

            throw new NotSupportedException(
                $"Unsupported type: {type.ToDisplayString()}");
        }

        public void GenerateWrite(
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            Resolve(type).GenerateWrite(
                this, builder, type, valueExpression);
        }

        public void GenerateRead(
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            Resolve(type).GenerateRead(
                this, builder, type, targetExpression);
        }

        public string GetVariableName(string prefix)
        {
            return $"__{prefix}_{variableCounter++}";
        }
    }
}