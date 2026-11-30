using System.Collections.Generic;
using System.Text;
using Microsoft.CodeAnalysis;

namespace BinaryFlow.Generator.Generation.Strategies
{
    public sealed class PrimitiveStrategy : ISerializationStrategy
    {
        private static readonly Dictionary<SpecialType, string> ReadMethods =
            new Dictionary<SpecialType, string>
            {
                { SpecialType.System_Boolean, "ReadBoolean" },
                { SpecialType.System_Byte, "ReadByte" },
                { SpecialType.System_SByte, "ReadSByte" },
                { SpecialType.System_Int16, "ReadInt16" },
                { SpecialType.System_UInt16, "ReadUInt16" },
                { SpecialType.System_Int32, "ReadInt32" },
                { SpecialType.System_UInt32, "ReadUInt32" },
                { SpecialType.System_Int64, "ReadInt64" },
                { SpecialType.System_UInt64, "ReadUInt64" },
                { SpecialType.System_Single, "ReadSingle" },
                { SpecialType.System_Double, "ReadDouble" },
                { SpecialType.System_Decimal, "ReadDecimal" },
                { SpecialType.System_Char, "ReadChar" }
            };

        public bool CanHandle(ITypeSymbol type)
        {
            return ReadMethods.ContainsKey(type.SpecialType);
        }

        public void GenerateWrite(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string valueExpression)
        {
            builder.AppendLine(
                $"writer.Write({valueExpression});");
        }

        public void GenerateRead(
            SerializationCodeGenerator generator,
            StringBuilder builder,
            ITypeSymbol type,
            string targetExpression)
        {
            if (type.SpecialType == SpecialType.System_Boolean)
            {
                builder.AppendLine(
                    $"{targetExpression} = context.ReadBoolean(reader);");

                return;
            }

            string method = ReadMethods[type.SpecialType];

            builder.AppendLine(
                $"{targetExpression} = reader.{method}();");
        }
    }
}