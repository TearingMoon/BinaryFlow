using BinaryFlow;


namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class WeaponData
    {
        public int Damage { get; set; }
        public float Weight { get; set; }
    }
}