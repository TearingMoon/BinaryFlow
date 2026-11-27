using BinaryFlow;

namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class PlayerData
    {
        public required string Name { get; set; }
        public int Level { get; set; }
    }
}