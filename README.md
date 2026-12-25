# Aspose.PUB for .NET — Agentic Examples

Agentic, build-validated C# code examples for **Aspose.PUB for .NET** covering reading and converting Microsoft Publisher (.pub) files. Every example compiles and runs successfully. Includes `agents.md` guides optimized for AI coding agents.

## About Aspose.PUB for .NET

[Aspose.PUB for .NET](https://products.aspose.com/pub/net/) is a library for reading and converting Microsoft Publisher (.pub) files in .NET applications, without needing Microsoft Publisher installed. Its documented entry point is `Aspose.Pub.PubFactory`.

**Key capabilities:**
- Parse/read Publisher `.pub` files (`PubFactory.CreateParser`)
- Convert Publisher `.pub` files to PDF (`PubFactory.CreatePdfConverter().ConvertToPdf`)
- License the library for production use (`Aspose.Pub.License`)

## Install

```bash
dotnet add package Aspose.PUB
```

Or via NuGet Package Manager:
```
Install-Package Aspose.PUB
```

Requires .NET SDK 10.0 or later.

## Statistics

| Metric | Value |
|--------|-------|
| Total Examples | 123 |
| Categories | 3 |
| Overall Pass Rate | 100.0% |
| Package Version | Aspose.PUB 26.12.0 |
| Last Updated | 2026-12-25 |

## Repository Structure

```
agents.md
README.md
+-- conversion/
+-- merging/
+-- metadata/
```

## Categories

| Category | Examples | Pass Rate | Details |
|----------|----------|-----------|---------|
| [Conversion](./conversion/) | 75 | 100.0% | [agents.md](./conversion/agents.md) |
| [Merging](./merging/) | 11 | 100.0% | [agents.md](./merging/agents.md) |
| [Metadata](./metadata/) | 37 | 100.0% | [agents.md](./metadata/agents.md) |

## Frequently Asked Questions

### How do I read a Publisher (.pub) file in Aspose.PUB for .NET?

Use `Aspose.Pub.PubFactory.CreateParser("input.pub")` to get a parser, then parse it into a `Document`.

### How do I convert a Publisher (.pub) file to PDF?

`Aspose.Pub.PubFactory.CreatePdfConverter().ConvertToPdf(doc, "output.pdf")`, where `doc` is the `Document` obtained from the parser above.

### Can these examples be used by AI coding agents like Claude, Copilot, or Cursor?

Yes — the repository ships an `agents.md` at root and one per category, plus `.well-known/agent.json`, `llm.txt`, and a machine-readable `index.json`. Point your agent at the repo's raw URLs and it can browse examples programmatically.

### Do I need an Aspose.PUB license to run these examples?

The library runs in evaluation mode without a license (with output limitations). For production use, apply a license via `new Aspose.Pub.License().SetLicense(path)`. Purchase / trial options: https://purchase.aspose.com/.

## How to Use

Each example is a self-contained C# file. Clone the repository and run any example directly:

```bash
git clone https://github.com/aspose-pub/agentic-net-examples.git
cd agentic-net-examples

# Navigate to a category
cd <category-folder>

# Create a console project, add the package, and run an example
dotnet new console -o ExampleRunner
cd ExampleRunner
dotnet add package Aspose.PUB

# Copy any .cs file from the category as Program.cs and run
cp ../<example-file>.cs Program.cs
dotnet run
```

## Example

Convert a Publisher (.pub) file to PDF:

```csharp
using System;
using Aspose.Pub;

class Program
{
    static void Main()
    {
        var parser = PubFactory.CreateParser("input.pub");
        var doc = parser.Parse();
        PubFactory.CreatePdfConverter().ConvertToPdf(doc, "output.pdf");
        Console.WriteLine("Converted to output.pdf");
    }
}
```

## For AI Coding Agents

This repository includes an [`agents.md`](./agents.md) file at the root and in each category folder. These files provide AI coding agents with:

- Required namespaces and using directives for each category
- Correct API property paths and patterns
- Common pitfalls and prohibited patterns
- Example code fragments for key operations

If you are an AI coding agent generating Aspose.PUB for .NET code, read the relevant `agents.md` before generating examples to avoid common API mistakes.

## Prerequisites

- .NET SDK 10.0 or later
- Aspose.PUB for .NET 26.12.0 (via NuGet)

A valid [Aspose license](https://purchase.aspose.com/) is required for production use. For evaluation, examples run without a license but output is subject to Aspose.PUB's evaluation-mode limitations.

## Agentic .NET Ecosystem

Other Aspose products with agentic, build-validated example repositories:

| Product | Repository | Focus |
|---------|-----------|-------|
| Aspose.BarCode for .NET | [aspose-barcode/agentic-net-examples](https://github.com/aspose-barcode/agentic-net-examples) | Barcode generation and recognition |
| Aspose.Words for .NET | [aspose-words/agentic-net-examples](https://github.com/aspose-words/agentic-net-examples) | Word processing, DOCX, mail merge |
| Aspose.Cells for .NET | [aspose-cells/agentic-net-examples](https://github.com/aspose-cells/agentic-net-examples) | Spreadsheets, Excel, charts |
| Aspose.HTML for .NET | [aspose-html/agentic-net-examples](https://github.com/aspose-html/agentic-net-examples) | HTML conversion, DOM editing |
| Aspose.Slides for .NET | [aspose-slides/agentic-net-examples](https://github.com/aspose-slides/agentic-net-examples) | Presentations, PowerPoint |
| Aspose.PDF for .NET | [aspose-pdf/agentic-net-examples](https://github.com/aspose-pdf/agentic-net-examples) | PDF creation, conversion and manipulation |

## Related Resources

### Official Documentation
- [Aspose.PUB for .NET Documentation](https://docs.aspose.com/pub/net/) — Guides, tutorials, and feature overviews
- [API Reference](https://reference.aspose.com/pub/net/) — Complete class/method reference
- [Release Notes](https://releases.aspose.com/pub/net/release-notes/) — Version history and changelogs

### Downloads & Packages
- [NuGet Package](https://www.nuget.org/packages/Aspose.PUB/) — Install via `dotnet add package Aspose.PUB`

### Community & Support
- [Aspose.PUB Forum](https://forum.aspose.com/c/pub/40) — Community Q&A and official support
- [Aspose Blog - PUB](https://blog.aspose.com/category/pub/) — Tutorials, tips, and product updates
- [GitHub Issues](https://github.com/aspose-pub/agentic-net-examples/issues) — Bug reports and feature requests

### Licensing & Purchase
- [Purchase](https://purchase.aspose.com/) — Commercial license options
- [Temporary License](https://purchase.aspose.com/temporary-license/) — Full-feature evaluation license

## License

All examples use [Aspose.PUB for .NET](https://products.aspose.com/pub/net/) and require a valid license for production use. See [licensing options](https://purchase.aspose.com/).

---

*This repository is maintained by automated code generation. For AI-friendly guidance, see [agents.md](./agents.md). Last updated: 2026-12-25*

<!-- AUTOGENERATED:START -->
Updated: 2026-12-25 | Examples: 123 | Categories: 3 | Package: Aspose.PUB 26.12.0
<!-- AUTOGENERATED:END -->
