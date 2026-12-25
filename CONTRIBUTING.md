# Contributing

Thank you for contributing to the Aspose.PUB for .NET agentic examples repository.

This repository is **mostly generated** by the Aspose.PUB Examples Generator. The generator produces `.cs` examples, the root and per-category `agents.md` guides, `index.json`, `README.md`, and `CONTRIBUTING.md`. Manual contributions are welcome for one-off fixes and additions, but should follow the rules below so the next regeneration does not undo your changes.

## How to Add or Fix a Standalone `.cs` Example

1. **Locate the right category folder.** Categories are kebab-case. Pick the folder that best matches the API surface your example exercises.
2. **Create a single self-contained `.cs` file** in that folder. The filename must be kebab-case and end in `.cs`. The file must compile and run as a standalone .NET 10.0 console application.
3. **Match the existing code style.** Use the patterns demonstrated in neighbouring examples:
   - `using` blocks with curly braces for all `IDisposable` types (never `using var`)
   - `Console.WriteLine` for success output, `Console.Error.WriteLine` for errors
4. **Do not include a `.csproj`.** The validation workflow synthesises one using the package version from `index.json` — shipping a `.csproj` per example would conflict.
5. **Reference input files defensively.** If your example expects a `.pub` input file, check existence with `File.Exists` and print a message on miss. The validator runs `dotnet run` with no input files; runtime failure on missing input is non-blocking.

## Generated-File Policy

The generator emits these files. **Do not hand-edit them** — the next regeneration overwrites manual changes:

- `agents.md` (root and every category folder)
- `index.json` (root)
- `README.md` (root)
- `CONTRIBUTING.md` (root)
- `CODE_OF_CONDUCT.md` (root)
- `SECURITY.md` (root)

If you find a problem in one of these, fix it upstream in the generator, then trigger a docs regeneration via `POST /github/docs/update`. The exception: you may add new sections to `CONTRIBUTING.md` — the generator only overwrites it when the content hash changes.

## Local Validation

Before opening a PR, validate that the example builds and runs against the pinned NuGet version:

```bash
# From any working directory
mkdir /tmp/pub-validate && cd /tmp/pub-validate
dotnet new console --framework net10.0
cp /path/to/your-example.cs Program.cs
dotnet add package Aspose.PUB --version 26.12.0
dotnet build --nologo /p:WarningLevel=0
dotnet run --no-build || true   # runtime failure on missing input is OK
```

The build must complete with `Build succeeded` and zero errors. Runtime errors from missing input files (e.g. `sample.png`) are tolerated — the build step is the gate.

## Common Build Errors

No Aspose.PUB-specific build-error table exists yet (unlike the aspose_mcp_barcode_agent
blueprint this was ported from, whose table recorded real, confirmed compile errors hit
across many generated examples). Add rows here as real ones are confirmed.

## Pull Request Notes

When opening a PR, describe:

- Which examples or categories changed.
- The exact validation commands you ran and the outcome.
- Whether you ran the binary (vs. only compiling).
- Any input files your example needs that are not in the repo.
- Confirmation that you did **not** hand-edit generated metadata (`agents.md`, `index.json`, `README.md`).

PRs that touch only generated files without a corresponding generator change will be asked to redirect upstream.
