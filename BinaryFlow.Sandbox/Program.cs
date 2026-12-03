using BinaryFlow;
using BinaryFlow.Tests;

var original = new CollectionData
{
    OptionalLevel = 25,
    OptionalHealth = null,

    Scores = new List<int> { 10, 20, 30 },

    NullableScores = new List<int?> { 10, null, 30 },

    Messages = new List<string?> { "Hello", null, "World" },

    Statistics = new Dictionary<string, int> { ["Kills"] = 120, ["Deaths"] = 30 },

    Groups = new Dictionary<string, List<int?>>
    {
        ["Alpha"] = new List<int?> { 1, 2, null },
        ["Bravo"] = new List<int?> { 10, null, 20 },
    },

    Weapons = new List<WeaponData?>
    {
        new WeaponData
        {
            Name = "Rifle",
            Damage = 45,
            Weight = 3.5f,
        },
        null,
    },

    Inventory = new Dictionary<string, WeaponData[]>
    {
        ["Primary"] = new[]
        {
            new WeaponData
            {
                Name = "Shotgun",
                Damage = 80,
                Weight = 4.2f,
            },
        },
    },
};

byte[] data = BinarySerializer.Serialize(original);

var restored = BinarySerializer.Deserialize<CollectionData>(data);

Console.WriteLine($"Size: {data.Length} bytes");

Console.WriteLine($"Level: {restored.OptionalLevel}");
Console.WriteLine($"Health: {restored.OptionalHealth?.ToString() ?? "null"}");

Console.WriteLine(string.Join(", ", restored.Scores));

Console.WriteLine(string.Join(", ", restored.NullableScores.Select(x => x?.ToString() ?? "null")));

Console.WriteLine(string.Join(", ", restored.Messages!.Select(x => x ?? "null")));

foreach (var entry in restored.Statistics)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

foreach (var entry in restored.Groups)
{
    Console.WriteLine(
        $"{entry.Key}: " + string.Join(", ", entry.Value.Select(x => x?.ToString() ?? "null"))
    );
}

foreach (var weapon in restored.Weapons)
{
    Console.WriteLine(weapon?.Name ?? "null");
}

foreach (var entry in restored.Inventory)
{
    foreach (var weapon in entry.Value)
    {
        Console.WriteLine($"{entry.Key}: {weapon.Name}");
    }
}

TransformData transform = new TransformData
{
    Position = new Vector3(1.0f, 2.0f, 3.0f),
    Rotation = new Vector3(0.0f, 90.0f, 0.0f),
    Scale = new Vector3(1.0f, 1.0f, 1.0f),
};

byte[] transformData = BinarySerializer.Serialize(transform);

var restoredTransform = BinarySerializer.Deserialize<TransformData>(transformData);

Console.WriteLine($"Position: {restoredTransform.Position}");
Console.WriteLine($"Rotation: {restoredTransform.Rotation}");
Console.WriteLine($"Scale: {restoredTransform.Scale}");
