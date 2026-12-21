using BinaryFlow.UnitTests.Models;
using Xunit;

namespace BinaryFlow.UnitTests.Compatibility;

public class RegressionTests
{
    private static byte[] Fixture(string name) => Convert.FromHexString(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "compatibility", name + ".hex")).Trim());

    [Fact]
    public void ReadAndWriteHistoricalLayout()
    {
        Assert.Equal(25, BinarySerializer.Deserialize<IntegerData>(Fixture("integer")).Value);
        Assert.Equal(Fixture("integer"), BinarySerializer.Serialize(new IntegerData { Value = 25 }));
        Assert.Equal("Mála", BinarySerializer.Deserialize<StringData>(Fixture("string")).Value);
        Assert.Equal(Fixture("string"), BinarySerializer.Serialize(new StringData { Value = "Mála" }));
    }

    [Fact]
    public void RejectEveryTruncatedString()
    {
        var bytes = Fixture("string");
        for (int i = 0; i < bytes.Length; i++)
            Assert.Throws<EndOfStreamException>(() => BinarySerializer.Deserialize<StringData>(bytes[..i]));
    }

    [Theory]
    [InlineData("0103EDA080")]
    [InlineData("018080808008")]
    [InlineData("0104F4908080")]
    public void RejectInvalidEncoding(string hex) =>
        Assert.Throws<InvalidDataException>(() => BinarySerializer.Deserialize<StringData>(Convert.FromHexString(hex)));

    private sealed class Marker : IBinaryFormatter<Marker>
    {
        public void Serialize(BinaryWriter writer, Marker value, SerializationContext context) { }
        public Marker Deserialize(BinaryReader reader, DeserializationContext context) => this;
    }

    [Fact]
    public void ConcurrentRegistrationPublishesWholeInstances()
    {
        var choices = new Marker[] { new(), new() };
        Parallel.For(0, 10000, i =>
        {
            FormatterRegistry<Marker>.Register(choices[i % 2]);
            Assert.Contains(FormatterRegistry<Marker>.Get(), choices.Cast<IBinaryFormatter<Marker>>());
        });
    }
}
