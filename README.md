# BinaryFlow

[![NuGet version](https://img.shields.io/nuget/vpre/BinaryFlow)](https://www.nuget.org/packages/BinaryFlow)
[![NuGet downloads](https://img.shields.io/nuget/dt/BinaryFlow)](https://www.nuget.org/packages/BinaryFlow)
[![GitHub release](https://img.shields.io/github/v/release/TearingMoon/BinaryFlow?include_prereleases)](https://github.com/TearingMoon/BinaryFlow/releases)
[![CI](https://img.shields.io/github/actions/workflow/status/TearingMoon/BinaryFlow/ci.yml?branch=main&label=CI)](https://github.com/TearingMoon/BinaryFlow/actions/workflows/ci.yml)
[![License](https://img.shields.io/github/license/TearingMoon/BinaryFlow)](https://github.com/TearingMoon/BinaryFlow/blob/main/LICENSE.md)

BinaryFlow generates C# formatters at compile time. The runtime and incremental generator target .NET Standard 2.0. The generator uses Roslyn 4.3.1. The repository builds with the .NET 10 SDK. Ordinary consumers need a compatible compiler, C# 9 or later and ModuleInitializerAttribute.

## Getting started

### .NET

Install [BinaryFlow from NuGet](https://www.nuget.org/packages/BinaryFlow) in each project declaring models. Include prereleases while the library is in preview.

```sh
dotnet add package BinaryFlow --prerelease
```

### Unity

With Git on your PATH, open **Window → Package Management → Package Manager → + → Install package from Git URL** and paste the following URL.

```text
https://github.com/TearingMoon/BinaryFlow.git#upm
```

The [upm branch](https://github.com/TearingMoon/BinaryFlow/tree/upm) contains the compiled package, including preview releases. Unity locks the resolved commit in Packages/packages-lock.json. To update, install the same URL again. To pin a revision, replace `upm` after the hash sign with the full package commit SHA.

Alternatively, download the **.tgz** asset from [GitHub Releases](https://github.com/TearingMoon/BinaryFlow/releases) and choose **Install package from tarball**. Use one installation method per project. See [Unity preview](#unity-preview) for assembly setup and tested configurations.

### Round trip

```csharp
using BinaryFlow;

var limits = new BinarySerializerOptions(maxPayloadSize: 4096, maxStringBytes: 128);
var bytes = BinarySerializer.Serialize(new Reading { Id = 7, Unit = "m" }, limits);
var copy = BinarySerializer.Deserialize<Reading>(bytes, limits);

[BinarySerializable]
public class Reading
{
    [BinaryMember(0)] public int Id { get; set; }
    [BinaryMember(1)] public string Unit { get; set; } = "";
    [BinaryIgnore] public int CachedValue;
}
```

Root values need a registered formatter. Use a concrete top-level non-generic class with an accessible parameterless constructor or a struct. Model inheritance is unsupported. Public writable instance fields and public non-indexed properties with public getters and setters participate. Automatic ordering puts properties before fields in compiler member order. Avoid relying on order across partial declarations. Adding any BinaryMember switches to explicit mode. Only annotated members participate, sorted by unique nonnegative ID. BinaryIgnore excludes a member.

Member strategies cover bool, char, signed and unsigned 8/16/32/64-bit integers, float, double, decimal, string, enums, nullable values, Guid, DateTime, DateTimeOffset, TimeSpan, generated or custom models, one-dimensional arrays, List<T>, Dictionary<TKey,TValue> and HashSet<T> with supported components.

## Custom formatters

Place this in its own file. The assembly attribute lets the generator validate the type and emit registration. Reference the registering assembly directly from projects using its types. Ensure that assembly initializes before use, especially for a formatter in a separate .NET assembly that otherwise never executes.

```csharp
using BinaryFlow;
using System.IO;

[assembly: BinaryFormatter(typeof(Units), typeof(UnitsFormatter))]

public struct Units { public int Count; }

public sealed class UnitsFormatter : IBinaryFormatter<Units>
{
    public void Serialize(BinaryWriter writer, Units value, SerializationContext context)
        => writer.Write(value.Count);

    public Units Deserialize(BinaryReader reader, DeserializationContext context)
        => new Units { Count = reader.ReadInt32() };
}
```

The incremental pipeline discovers attributes, validates declarations and dependencies, selects member strategies and emits formatters plus one initializer per assembly. Operation contexts dispatch through FormatterRegistry<T>.Register and Get without runtime code generation. Use a single owner per type. Repeated registration replaces the previous instance. Concurrent readers see a whole instance, but replacement during a graph operation can mix implementations. Use stateless, thread-safe formatters and register before processing data.

## Wire contract

The root formatter writes consecutive members without a header, type tag, ID, version or root presence byte. For the example the hex bytes are `07 00 00 00 01 01 6D`. Both ends must agree on layout. Adding, dropping, reordering or changing members can break existing data. Unknown fields cannot be skipped.

* Numeric primitives use little-endian BinaryWriter conventions. Boolean bytes are 0 or 1. Char uses UTF-8. Enums use their underlying integer.
* Strings and nested reference models carry a Boolean presence byte. Present strings use a 7-bit encoded UTF-8 byte count followed by strict UTF-8 bytes. Nullable value types carry a presence byte before the underlying value. Nullability annotations affect acceptance.
* Collections use a signed Int32 count with -1 for null, followed by elements in enumeration order. Dictionary entries write key then value. Set and dictionary order is not canonical.
* Guid uses the 16 bytes from ToByteArray. DateTime uses ToBinary, TimeSpan uses Int64 ticks, and DateTimeOffset uses Int64 clock ticks followed by signed Int16 offset minutes. Custom formatters own their payload layout.

## Limits and trust

BinarySerializerOptions defaults to depth 64, 100,000 objects, 100,000 elements per collection, 1,000,000 cumulative elements, 65,536 bytes per string, 16 MiB cumulative string bytes and 64 MiB payload size. Positive limits apply per operation. An empty collection costs at least one element. Lower limits for small messages and bound transport input before allocating the byte array.

The reader checks lengths and rejects trailing data. Serialization rejects cycles, null reference roots and polymorphic reference values. Shared references are serialized by value. Limits do not cap total heap usage or CPU time. A short malicious input can request a large collection before truncation is detected. Constructors, setters and custom formatters run trusted code. Use context methods for strings and nested objects and validate custom lengths before allocation. Validate application invariants separately. The format provides no authentication or confidentiality.

## Generator errors

| Code | Correction |
| --- | --- |
| BF0001 | Use a supported member type or supply a formatter. |
| BF0002 | Give each member a distinct ID. |
| BF0003 | Provide an accessible parameterless constructor. |
| BF0004 | Make the annotated member public and writable. |
| BF0005 | Include required members. |
| BF0006 | Use a supported top-level concrete declaration. |
| BF0007 | Remove model inheritance. |
| BF0008 | Use a nonnegative integer ID. |
| BF0009 | Choose either BinaryIgnore or BinaryMember. |
| BF0010 | Fix the referenced model first. |
| BF0011 | Check formatter accessibility, constructor, target, interface and duplicate registrations. |

## Unity preview

The package targets Unity 6.3 (6000.3). That editor version still needs testing.

Manual round-trip tests on Unity 6000.6.4f1 passed in the Editor with domain reload enabled and disabled, and in Windows players using Mono and IL2CPP. The IL2CPP test used High managed stripping. The test model included primitives, a list, Vector3 and Quaternion. Other player platforms remain unverified.

The Unity integration uses AlwaysLinkAssembly so the linker processes the generated startup callback even when game code only references Unity value types. The Windows test required no project-specific link.xml.

To build a local tarball from source, use a fresh checkout with Python 3 and the .NET 10 SDK.

```sh
dotnet build -c Release --artifacts-path artifacts
dotnet test -c Release --artifacts-path artifacts --no-build
python eng/upm.py artifacts
```

In Package Manager choose Install package from tarball and select the generated .tgz in artifacts. The Unity directory alone lacks compiled DLLs. Import the Round trip sample and attach RoundTrip to a scene object. Reference BinaryFlow.Unity from model assembly definitions. The generator DLL has the RoslynAnalyzer label and disabled plugin platforms. Keep it out of player references.

The Unity assembly registers Vector2, Vector3, Vector4, Vector2Int, Vector3Int, Quaternion and Color in component order (xyzw or rgba, Int32 for integer vectors and Single otherwise). Under UNITY_6000_0_OR_NEWER each generated assembly registers at SubsystemRegistration on each Play Mode entry. Use serialization after that phase. Edit Mode initialization is not provided.

Add "com.tearingmoon.binaryflow" to the project manifest's testables array and enable Unity Test Framework. Run RoundTripTests in Play Mode twice with domain reload enabled and twice disabled. Repeat in Mono and IL2CPP test players with high managed stripping, checking the restored values and 28-byte payload. Record editor version, target and backend. The manual unity.yml job needs a licensed Linux runner labeled unity-6000.3, Python 3, a project template with Test Framework, and UNITY_EDITOR pointing to the editor executable.

## Benchmarks

Run from the repository root with .NET 10. The full suite includes 20 codec cases, 66 member-access cases and 12 primitive array cases. For a fast correctness check without timing, use `dotnet run -c Release --project BinaryFlow.Benchmarks -- --validate`. Each invocation refreshes the payload CSVs. Archive earlier reports before starting a new run.

### Quick array check

```sh
dotnet run -c Release --project BinaryFlow.Benchmarks -- --quick
```

This runs the four byte[] and int[] read/write cases at 1,024 elements using ShortRun. Reports go to `BenchmarkDotNet.Artifacts/quick/` so prior full results remain intact. Use this for quick feedback. Compare like-for-like jobs for performance claims.

### Full runtime suite

```sh
dotnet run -c Release --project BinaryFlow.Benchmarks -- --filter "*" --exporters json
```

Use double quotes in Windows Command Prompt (cmd.exe). Single quotes become part of the filter. To measure only BinaryFlow serialization with eight samples, run

```sh
dotnet run -c Release --project BinaryFlow.Benchmarks -- --filter "Comparison.Serialize(Count: 8, Format: BinaryFlow)" --exporters json
```

BenchmarkDotNet measures serialization to new byte arrays and deserialization from prepared buffers for BinaryFlow, System.Text.Json, MessagePack, MemoryPack and a manual BinaryReader/BinaryWriter implementation. Each uses the same ID, UTF-8 text and 8 or 1,024 sequential integers. Setup checks round trips. Manual code assumes valid non-null inputs. It omits general validation. Results depend on this distribution, hardware and runtime.

### Primitive arrays

```sh
dotnet run -c Release --project BinaryFlow.Benchmarks -- --filter "PrimitiveArrays.*" --exporters json
```

The array suite isolates byte[] and int[] members at 8, 1,024 and 16,384 elements. See `BenchmarkDotNet.Artifacts/array-payload.csv` for sizes. Both arrays retain their signed Int32 length prefix. The built-in little-endian path copies Int32 data directly between arrays and internal buffers. External streams and big-endian platforms retain scalar Int32 processing. Other element types keep their existing strategies.

### Generated code and reflection

```sh
dotnet run -c Release --project BinaryFlow.Benchmarks -- --filter "MemberAccess.*" --exporters json
dotnet run -c Release --project BinaryFlow.Benchmarks -- --filter "*MemberAccess*Wide50*" --job Short --exporters json
```

MemberAccess compares generated formatters, cached PropertyInfo arrays and GetProperties per object. Both reflection modes use GetValue and SetValue with type checks. Per-object discovery can still benefit from CLR caches. Reflection lives exclusively in the benchmark project. These measurements cover steady-state execution, including boxing, with setup and registration outside the timed methods.

| Model | Workload |
| --- | --- |
| Packet8, Packet1024 | Same packet as Comparison |
| Wide50, Wide100 | Independent Int32 properties with distinct values |
| Nested | Envelope containing a packet and a two-property item |
| Objects1000, Structs1000 | Lists of 1,000 two-property classes or structs |
| Ascii16, Ascii4096, Unicode16, Unicode4096 | Repeated ASCII or three-byte UTF-8 characters, counted in characters |

All modes use BinaryFlow contexts and wire codecs. Nested and list containers use generated traversal in every mode so only leaf member access varies. Setup verifies byte equality against generated serialization and compares decoded values independently using JSON. Compare modes within a model. The extra delegate dispatch in MemberAccess differs from the original Comparison suite.

### Consumer build time

```sh
python BinaryFlow.Benchmarks/build_times.py
python BinaryFlow.Benchmarks/build_times.py --models 1 50 100 --repeats 8
```

Use Python 3.10+ and the .NET 10 SDK. The script prebuilds the runtime and analyzer, then restores a temporary consumer once. Both configurations include the runtime and identical annotated models. Only the analyzer reference changes. The control cannot serialize the models. The script checks the number of emitted formatters before measuring.

By default, each of 1 and 100 models gets one discarded warm-up pair and eight measured pairs with alternating order. Each variant builds with --no-incremental (full), immediately builds again (noop), then rebuilds after changing an unrelated C# file (edit). Measurements include dotnet process startup, MSBuild and compilation of generated code. They exclude restore and do not measure Unity reloads, IL2CPP, cold startup or individual Roslyn pipeline steps.

### Reports

Under `BenchmarkDotNet.Artifacts/`, see `payload.csv` and `member-payload.csv` for bytes, and `results/` for latency, operations per second and allocated bytes. The build script writes `build/raw.csv`, `build/summary.csv` and `build/environment.json`. Summary deltas subtract the disabled median from the enabled median. Inspect raw variation before interpreting small differences. Run sequentially on an idle machine and record the commit. The manual Benchmarks workflow exports both suites. Dry jobs only check execution.

## Distribution

For a local NuGet build, run `dotnet pack BinaryFlow.Runtime -c Release -o artifacts/packages`. After a successful GitHub release, the release workflow unpacks the same tested tarball at the root of the independent `upm` branch. Keep this branch separate from `main`. If synchronization fails, rerun only the failed job.

CI builds, tests, packs and runs a clean package consumer on Windows, Linux and macOS. Run `python eng/smoke.py artifacts/packages` after packing a single version locally. SDK Source Link maps portable symbols to the Git commit. Build release packages from a clean tree.

Before pushing a release tag, protect the release environment with required reviewers, configure NUGET_USER and a [NuGet trusted publishing policy](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) for release.yml and that environment. Match both package versions to the tag without its leading v. Pushing a matching v tag triggers tests, NuGet publishing and a GitHub release containing the packages and UPM tarball. No long-lived NuGet key is needed.

MIT license. See LICENSE.md.
