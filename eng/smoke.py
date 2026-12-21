"""Install the local package into an isolated consumer without a project reference."""
import subprocess
import sys
import tempfile
import zipfile
from pathlib import Path
from xml.etree import ElementTree

package, = Path(sys.argv[1]).resolve().glob("BinaryFlow.*.nupkg")
with zipfile.ZipFile(package) as archive:
    dlls = {name for name in archive.namelist() if name.endswith(".dll")}
    assert dlls == {"lib/netstandard2.0/BinaryFlow.Runtime.dll",
                    "analyzers/dotnet/cs/BinaryFlow.Generator.dll"}, dlls
    manifest = ElementTree.fromstring(archive.read("BinaryFlow.nuspec"))
    assert not manifest.findall(".//{*}dependency")
    version = manifest.findtext(".//{*}version")
with tempfile.TemporaryDirectory() as directory:
    root = Path(directory)
    (root / "Smoke.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup><TargetFramework>net10.0</TargetFramework><OutputType>Exe</OutputType>
      <LangVersion>9</LangVersion></PropertyGroup>
      <ItemGroup><PackageReference Include="BinaryFlow" Version="{version}" /></ItemGroup>
    </Project>""")
    (root / "Program.cs").write_text("""
using BinaryFlow;
var data = BinarySerializer.Serialize(new Sample { Id = 42 });
return BinarySerializer.Deserialize<Sample>(data).Id == 42 ? 0 : 1;
[BinarySerializable] public class Sample { public int Id; }
""")
    subprocess.run(["dotnet", "restore", "--source", str(package.parent),
                    "--packages", str(root / "packages")], cwd=root, check=True)
    subprocess.run(["dotnet", "run", "--no-restore"], cwd=root, check=True)
