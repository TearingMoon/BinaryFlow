using BinaryFlow;

namespace BinaryFlow.Tests
{
    [BinarySerializable]
    public class OrderedData
    {
        [BinaryMember(2)]
        public int Third;

        [BinaryMember(0)]
        public int First { get; init; }

        [BinaryIgnore]
        public int Ignored { get; set; }

        [BinaryMember(1)]
        public int Second { get; init; }
    }
}