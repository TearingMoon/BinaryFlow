using System;

namespace BinaryFlow
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class BinarySerializableAttribute : Attribute
    {
    }
}