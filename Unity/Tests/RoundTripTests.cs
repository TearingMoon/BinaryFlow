using BinaryFlow;
using NUnit.Framework;
using UnityEngine;

[BinarySerializable]
public class PositionPacket
{
    public Vector3 Position;
    public Color Tint;
}

[BinarySerializable]
public class PrimitiveArrayPacket
{
    [BinaryMember(0)] public byte[] Bytes;
    [BinaryMember(1)] public int[] Numbers;
}

public class RoundTripTests
{
    [Test]
    public void PrimitiveArraysUseLittleEndianPayloads()
    {
        var packet = new PrimitiveArrayPacket {
            Bytes = new byte[] { 255 },
            Numbers = new[] { -1, 0x12345678 }
        };
        var bytes = BinarySerializer.Serialize(packet);
        CollectionAssert.AreEqual(new byte[] {
            1, 0, 0, 0, 255, 2, 0, 0, 0, 255, 255, 255, 255, 120, 86, 52, 18
        }, bytes);
        var copy = BinarySerializer.Deserialize<PrimitiveArrayPacket>(bytes);
        CollectionAssert.AreEqual(packet.Bytes, copy.Bytes);
        CollectionAssert.AreEqual(packet.Numbers, copy.Numbers);
    }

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
