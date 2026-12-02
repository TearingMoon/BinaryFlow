using BinaryFlow;
using System.Collections.Generic;

namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class CollectionData
    {
        public int? OptionalLevel { get; init; }

        public float? OptionalHealth { get; init; }

        public required List<int> Scores { get; init; }

        public required List<int?> NullableScores { get; init; }

        public List<string?>? Messages { get; init; }

        public required Dictionary<string, int> Statistics { get; init; }

        public required Dictionary<string, List<int?>> Groups { get; init; }

        public required List<WeaponData?> Weapons { get; init; }

        public required Dictionary<string, WeaponData[]> Inventory { get; init; }
    }
}