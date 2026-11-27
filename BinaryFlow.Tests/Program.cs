using BinaryFlow;
using BinaryFlow.Generated;
using BinaryFlow.Tests;

FormatterRegistry<PlayerData>.Register(
    new PlayerDataFormatter()
);

var player = new PlayerData
{
    Name = "David",
    Level = 25
};

byte[] data = BinarySerializer.Serialize(player);

PlayerData restored =
    BinarySerializer.Deserialize<PlayerData>(data);

Console.WriteLine($"Name: {restored.Name}");
Console.WriteLine($"Level: {restored.Level}");
Console.WriteLine($"Size: {data.Length} bytes");

Console.WriteLine(Convert.ToHexString(data));