using System;

namespace BinaryFlow
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class BinaryFormatterAttribute : Attribute
    {
        public Type TargetType { get; }

        public Type FormatterType { get; }

        public BinaryFormatterAttribute(Type targetType, Type formatterType)
        {
            TargetType = targetType;
            FormatterType = formatterType;
        }
    }
}
