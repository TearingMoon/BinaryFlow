"""Measure the cost of loading BinaryFlow's analyzer in an isolated consumer."""
import argparse
import csv
import json
import platform
import statistics
import subprocess
import tempfile
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="BinaryFlow.Runtime" HintPath="../bin/BinaryFlow.Runtime/release/BinaryFlow.Runtime.dll" />
    <Analyzer Include="../bin/BinaryFlow.Generator/release/BinaryFlow.Generator.dll"
              Condition="'$(UseGenerator)' == 'true'" />
  </ItemGroup>
</Project>"""
MODEL = """[BinaryFlow.BinarySerializable]
public class Model%d {
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int[] Samples { get; set; } = [];
}
"""


def dotnet(folder, *args):
    result = subprocess.run(["dotnet", *args], cwd=folder, stdout=subprocess.PIPE,
                            stderr=subprocess.STDOUT, text=True, errors="replace")
    if result.returncode:
        raise SystemExit(result.stdout)
    return result.stdout.strip()


def measure(folder, count, repeats):
    (folder / "Models.cs").write_text("".join(MODEL % i for i in range(count)))
    build = ["build", "-c", "Release", "--no-restore", "-v:q"]
    # Confirm that the control and treatment really differ before timing either.
    for enabled in ("false", "true"):
        output = f"obj/check-{count}-{enabled}"
        dotnet(folder, *build, "--no-incremental", f"-p:UseGenerator={enabled}",
               "-p:EmitCompilerGeneratedFiles=true", f"-p:CompilerGeneratedFilesOutputPath={output}")
        actual = len(list((folder / output).rglob("*Formatter.g.cs")))
        if actual != (count if enabled == "true" else 0):
            raise SystemExit(f"Unexpected formatter count: {actual} (generator={enabled})")

    for pair in range(repeats + 1):
        order = ("false", "true") if pair % 2 else ("true", "false")
        for enabled in order:
            for mode in ("full", "noop", "edit"):
                if mode == "edit":
                    (folder / "Other.cs").write_text(
                        f"public class Other {{ public int Value => {pair * 2 + int(enabled == 'true')}; }}")
                args = [*build, f"-p:UseGenerator={enabled}"]
                if mode == "full":
                    args.append("--no-incremental")
                start = time.perf_counter_ns()
                dotnet(folder, *args)
                elapsed = (time.perf_counter_ns() - start) / 1e6
                if pair:
                    yield count, mode, pair, enabled, elapsed


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--models", nargs="+", type=int, default=[1, 100])
    parser.add_argument("--repeats", type=int, default=8)
    options = parser.parse_args()
    if min(options.models) < 1 or options.repeats < 1 or len(set(options.models)) != len(options.models):
        parser.error("Use positive, distinct model counts and positive repeats.")
    out = ROOT / "BenchmarkDotNet.Artifacts" / "build"
    out.mkdir(parents=True, exist_ok=True)
    metadata = dict(sdk=dotnet(ROOT, "--version"), platform=platform.platform(),
                    processor=platform.processor(), **vars(options))
    (out / "environment.json").write_text(json.dumps(metadata, indent=2))
    with tempfile.TemporaryDirectory() as work:
        dotnet(ROOT, "build", "BinaryFlow.Runtime", "-c", "Release", "--artifacts-path", work)
        folder = Path(work) / "consumer"
        folder.mkdir()
        (folder / "Consumer.csproj").write_text(PROJECT)
        dotnet(folder, "restore")
        with (out / "raw.csv").open("w", newline="") as raw, (out / "summary.csv").open("w", newline="") as summary:
            samples, medians = csv.writer(raw), csv.writer(summary)
            samples.writerow(["models", "mode", "pair", "generator", "elapsed_ms"])
            medians.writerow(["models", "mode", "off_ms", "on_ms", "delta_ms", "delta_percent"])
            for count in options.models:
                rows = list(measure(folder, count, options.repeats))
                samples.writerows(rows)
                for mode in ("full", "noop", "edit"):
                    off, on = [statistics.median(r[4] for r in rows if r[1] == mode and r[3] == flag)
                               for flag in ("false", "true")]
                    values = (off, on, on - off, 100 * (on / off - 1))
                    medians.writerow([count, mode, *(round(x, 3) for x in values)])
                    print(f"Models={count}, {mode}: {off:.1f} -> {on:.1f} ms ({on-off:+.1f} ms)", flush=True)


if __name__ == "__main__":
    main()
