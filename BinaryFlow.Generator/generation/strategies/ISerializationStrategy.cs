using Microsoft.CodeAnalysis;
using System.Text;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public interface ISerializationStrategy
    {
        bool CanHandle(ITypeSymbol type);

        void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression);

        void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression);
    }
}