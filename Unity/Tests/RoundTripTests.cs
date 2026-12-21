using BinaryFlow;
using NUnit.Framework;
using UnityEngine;

[BinarySerializable]
public class PositionPacket
{
    public Vector3 Position;
    public Color Tint;
}

public class RoundTripTests
{
    [Test]
    public void PlayerStartupRegistersBothAssemblies()
    {
        var packet = new PositionPacket { Position = Vector3.one, Tint = Color.red };
        var bytes = BinarySerializer.Serialize(packet);
        Assert.AreEqual(28, bytes.Length);
        var copy = BinarySerializer.Deserialize<PositionPacket>(bytes);
        Assert.AreEqual(packet.Position, copy.Position);
        Assert.AreEqual(packet.Tint, copy.Tint);
    }
}
