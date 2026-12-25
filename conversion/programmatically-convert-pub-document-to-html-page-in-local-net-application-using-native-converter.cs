// Title: Convert a PUB document to HTML using Aspose.Pub native converter
// Description: Demonstrates how to load a Microsoft Publisher (.pub) file and convert it to an HTML page in a .NET console application.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, and IPubConverter to transform Publisher files into web-friendly formats. Typical use cases include publishing content online, creating previews, or integrating Publisher documents into web applications. Developers often need to programmatically convert PUB files to HTML, PDF, or image formats using the native conversion engine.
// Prompt: Programmatically convert a PUB document to HTML page in a local .NET application using the native converter.
// Tags: pub conversion html aspnet aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Microsoft Publisher file to HTML using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs the conversion and reports success or errors.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the input PUB file and the desired HTML output file.
        string inputPath = "example.pub";
        string outputPath = "example.html";

        try
        {
            // Create a parser for the input file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Create a converter using the native Aspose.Pub engine.
            IPubConverter converter = PubFactory.CreatePubConverter();

            // Convert the parsed document to HTML and save it to the output path.
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);

            // Inform the user that the conversion succeeded.
            Console.WriteLine("Conversion to HTML completed successfully.");
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}