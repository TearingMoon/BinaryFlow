using System.Numerics;
using BinaryFlow;

namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class PlayerData
    {
        public required string Name { get; init; }
        public int Level { get; init; }
        public float Health { get; init; }

        public WeaponData? PrimaryWeapon { get; init; }

        public required WeaponData[] Inventory { get; init; }
    }
}