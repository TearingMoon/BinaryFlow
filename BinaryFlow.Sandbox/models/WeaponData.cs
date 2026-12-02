using BinaryFlow;


namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class WeaponData
    {
        public required string Name { get; init; }
        public int Damage { get; init; }
        public float Weight { get; init; }
    }
}