using System;

namespace BinaryFlow
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class BinaryMemberAttribute : Attribute
    {
        public int Id { get; }

        public BinaryMemberAttribute(int id)
        {
            Id = id;
        }
    }
}