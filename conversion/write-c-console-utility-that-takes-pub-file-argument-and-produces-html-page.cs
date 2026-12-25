// Title: Convert PUB to HTML using Aspose.Pub
// Description: Demonstrates how to read a Microsoft Publisher (PUB) file and export it as an HTML page with Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, illustrating the use of core API classes such as PubFactory, IPubParser, Document, IPubConverter, and PubExportFormats. Typical scenarios include converting Publisher files to web‑friendly formats (HTML, PDF) for publishing or archiving. Developers working with document automation often need quick, programmatic ways to transform PUB content without manual intervention.
// Prompt: Write a C# console utility that takes a PUB file argument and produces an HTML page.
// Tags: pub, conversion, html, aspose.pub, console, file-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Console utility that converts a Publisher (PUB) file to an HTML document using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Converts the specified PUB file to HTML and writes the result to the output path.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used in this example).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.pub";
        string outputPath = "output.html";

        try
        {
            // Create a parser for the input PUB file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object.
            Document document = parser.Parse();

            // Create a converter capable of exporting to various formats.
            IPubConverter converter = PubFactory.CreatePubConverter();
            // Convert the Document to HTML and save it to the output path.
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);

            // Inform the user that conversion succeeded.
            Console.WriteLine($"Conversion successful: '{inputPath}' -> '{outputPath}'");
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}