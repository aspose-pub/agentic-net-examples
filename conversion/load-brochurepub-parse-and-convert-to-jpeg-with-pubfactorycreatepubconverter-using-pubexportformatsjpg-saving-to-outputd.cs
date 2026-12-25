// Title: Convert PUB brochure to JPEG using Aspose.Pub
// Description: Demonstrates loading a .pub file, parsing it, and converting it to a JPEG image with Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, illustrating how to use PubFactory, IPubParser, and IPubConverter to transform Publisher files into image formats. Typical use cases include generating thumbnails, creating web‑ready previews, or extracting visual content from .pub documents. Developers frequently need to parse a PUB file, access its Document model, and export pages to formats such as JPEG, PNG, or PDF.
// Prompt: Load brochure.pub, parse, and convert to JPEG with PubFactory.CreatePubConverter using PubExportFormats.Jpg, saving to OutputDir/brochure.jpg.
// Tags: pub conversion, jpeg output, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that loads a .pub file, parses it, and converts it to a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs parsing and conversion, handling missing input files and ensuring the output directory exists.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "brochure.pub";
        string outputPath = Path.Combine("OutputDir", "brochure.jpg");

        Document document;
        try
        {
            // Create a parser for the input PUB file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Inform the user if the input file cannot be found and exit with an error code
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a converter and export the document to JPEG format
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Jpg);
    }
}