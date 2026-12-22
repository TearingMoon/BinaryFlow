using BinaryFlow.Generator.Tests.Infrastructure;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Xunit;

public class UnityTests
{
    [Fact]
    public void TwoAssembliesRegisterOnFirstAndRepeatedStartup()
    {
        var first = GeneratorTestHelper.Unity("First", """
            namespace UnityEngine {
                public enum RuntimeInitializeLoadType { SubsystemRegistration }
                public class RuntimeInitializeOnLoadMethodAttribute : System.Attribute {
                    public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType phase) {}
                }
            }
            [BinaryFlow.BinarySerializable] public class Item { public int Id; }
            """);
        var bytes = Emit(first);
        var second = GeneratorTestHelper.Unity("Second", """
            using BinaryFlow;
            [BinarySerializable] public class Box {
                public Item Value = new Item();
                public static int Check() => BinarySerializer.Deserialize<Box>(
                    BinarySerializer.Serialize(new Box { Value = new Item { Id = 42 } })).Value.Id;
            }
            """, MetadataReference.CreateFromImage(bytes));
        var a = System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromStream(new MemoryStream(bytes));
        var b = System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromStream(new MemoryStream(Emit(second)));
        for (int i = 0; i < 2; i++)
        {
            foreach (var assembly in new[] { b, a })
            {
                var method = assembly.GetType("BinaryFlow.Generated.FormatterRegistration")!
                    .GetMethod("Initialize", BindingFlags.Static | BindingFlags.NonPublic)!;
                Assert.Contains(method.CustomAttributes, x =>
                    x.AttributeType.FullName == "UnityEngine.RuntimeInitializeOnLoadMethodAttribute");
                method.Invoke(null, null);
            }
            Assert.Equal(42, b.GetType("Box")!.GetMethod("Check")!.Invoke(null, null));
        }
    }

    [Fact]
    public void UnityPackageExportsCustomTypesToConsumer()
    {
        var source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Formatters.cs.txt"));
        var package = GeneratorTestHelper.Unity("UnityPackage", source + """
            namespace UnityEngine.Scripting {
                [System.AttributeUsage(System.AttributeTargets.Assembly)]
                public sealed class AlwaysLinkAssemblyAttribute : System.Attribute {}
            }

            namespace UnityEngine {
                public enum RuntimeInitializeLoadType { SubsystemRegistration }
                public class RuntimeInitializeOnLoadMethodAttribute : System.Attribute {
                    public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType phase) {}
                }
                public struct Vector2 {
                    public float x, y;
                    public Vector2(float x, float y) : this() {}
                }
                public struct Vector3 {
                    public float x, y, z;
                    public Vector3(float x, float y, float z) : this() {}
                }
                public struct Vector4 {
                    public float x, y, z, w;
                    public Vector4(float x, float y, float z, float w) : this() {}
                }
                public struct Quaternion {
                    public float x, y, z, w;
                    public Quaternion(float x, float y, float z, float w) : this() {}
                }
                public struct Color {
                    public float r, g, b, a;
                    public Color(float r, float g, float b, float a) : this() {}
                }
                public struct Vector2Int {
                    public int x, y;
                    public Vector2Int(int x, int y) : this() {}
                }
                public struct Vector3Int {
                    public int x, y, z;
                    public Vector3Int(int x, int y, int z) : this() {}
                }
            }
            """);
        Assert.Contains(package.OutputCompilation.Assembly.GetAttributes(), attribute =>
            attribute.AttributeClass?.ToDisplayString() == "UnityEngine.Scripting.AlwaysLinkAssemblyAttribute");
        var consumer = GeneratorTestHelper.Unity("Consumer", """
            [BinaryFlow.BinarySerializable]
            public class PositionPacket {
                public UnityEngine.Vector3 Position;
                public UnityEngine.Color Tint;
            }
            """, MetadataReference.CreateFromImage(Emit(package)));
        Emit(consumer);
    }

    [Fact]
    public void NullableDisabledModelCompilesWithoutNullableWarnings()
    {
        var result = GeneratorTestHelper.Unity("UnityPlayer", """
            #nullable disable
            namespace UnityEngine {
                public enum RuntimeInitializeLoadType { SubsystemRegistration }
                public class RuntimeInitializeOnLoadMethodAttribute : System.Attribute {
                    public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType phase) {}
                }
            }
            [BinaryFlow.BinarySerializable]
            public class PlayerData {
                public string Name { get; set; }
                public System.Collections.Generic.List<int> Inventory { get; set; }
            }
            """);
        Emit(result);
        Assert.DoesNotContain(result.CompilationDiagnostics,
            diagnostic => diagnostic.Id.StartsWith("CS86", StringComparison.Ordinal));
    }

    private static byte[] Emit(GeneratorTestResult result)
    {
        GeneratorTestHelper.AssertSuccessful(result);
        using var buffer = new MemoryStream();
        var emitted = result.OutputCompilation.Emit(buffer);
        Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics));
        return buffer.ToArray();
    }
}
