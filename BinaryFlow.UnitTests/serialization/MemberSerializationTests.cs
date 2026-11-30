using BinaryFlow;
using Xunit;

namespace BinaryFlow.UnitTests.Serialization;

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

    public int Unmarked { get; set; }
}

public sealed class MemberSerializationTests
{
    [Fact]
    public void Members_AreSerializedInIdentifierOrder()
    {
        var original = new OrderedData
        {
            First = 10,
            Second = 20,
            Third = 30,
            Ignored = 100,
            Unmarked = 200
        };

        byte[] expected =
        {
            10, 0, 0, 0,
            20, 0, 0, 0,
            30, 0, 0, 0
        };

        byte[] data =
            BinarySerializer.Serialize(original);

        Assert.Equal(expected, data);

        var restored =
            BinarySerializer.Deserialize<OrderedData>(data);

        Assert.Equal(10, restored.First);
        Assert.Equal(20, restored.Second);
        Assert.Equal(30, restored.Third);
        Assert.Equal(0, restored.Ignored);
        Assert.Equal(0, restored.Unmarked);
    }
}