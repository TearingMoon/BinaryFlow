using BinaryFlow;

namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class TransformData
    {
        public Vector3 Position { get; set; }

        public Vector3 Rotation { get; set; }

        public Vector3 Scale { get; set; }
    }
}
