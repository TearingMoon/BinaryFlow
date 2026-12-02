using BinaryFlow;

namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class GameData
    {
        public int Version { get; init; }

        public required PlayerData Player { get; init; }
    }
}