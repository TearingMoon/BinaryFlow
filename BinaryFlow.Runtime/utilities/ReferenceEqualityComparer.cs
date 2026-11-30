using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BinaryFlow
{
    internal sealed class ReferenceEqualityComparer
        : IEqualityComparer<object>
    {
        public static ReferenceEqualityComparer Instance { get; } =
            new ReferenceEqualityComparer();

        private ReferenceEqualityComparer()
        {
        }

        public new bool Equals(object x, object y)
        {
            return ReferenceEquals(x, y);
        }

        public int GetHashCode(object obj)
        {
            return RuntimeHelpers.GetHashCode(obj);
        }
    }
}