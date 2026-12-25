// Title: Convert PUB document to HTML with relative output path
// Description: Demonstrates how to parse a PUB file and convert it to HTML, saving the result to a relative path.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, and IPubConverter to transform PUB documents into other formats such as HTML. Typical use cases include batch conversion of publishing files to web‑friendly formats. Developers often need to specify output locations and handle file‑system errors when automating such conversions.
// Prompt: Specify a relative output path for the generated HTML file when converting from a PUB document.
// Tags: pub conversion html output path aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a PUB file to HTML using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and converts it to HTML, saving to a relative output path.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file path (relative to the executable)
        string inputPath = "sample.pub";

        // Build the relative output path for the generated HTML file
        string outputPath = Path.Combine("output", "sample.html");

        try
        {
            // Create a parser for the PUB document
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the document into an in‑memory representation
            Document document = parser.Parse();

            // Create a converter capable of exporting to various formats
            IPubConverter converter = PubFactory.CreatePubConverter();
            // Convert the document to HTML and write it to the specified output path
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be found or accessed
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }

        // Inform the user that conversion succeeded and indicate the output location
        Console.WriteLine($"Conversion completed. HTML saved to: {outputPath}");
    }
}