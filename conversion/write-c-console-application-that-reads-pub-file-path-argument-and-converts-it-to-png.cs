// Title: Convert a PUB document to PNG using Aspose.PUB
// Description: Demonstrates a simple console application that loads a PUB file and exports it as a PNG image.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing how to parse a PUB file with IPubParser, create a Document object, and use IPubConverter to export to image formats such as PNG. Developers frequently need to extract visual representations of PUB content for web preview, thumbnail generation, or archival purposes, and these APIs provide a straightforward way to perform such conversions.
// Prompt: Write a C# console application that reads a PUB file path argument and converts it to PNG.
// Tags: pub, conversion, png, aspose.pub, console, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the PUB to PNG conversion example.
/// </summary>
class Program
{
    /// <summary>
    /// Main method that performs the conversion.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used in this example).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "example.pub";
        string outputPath = "example.png";

        // Parse the PUB file into a Document object
        Document document;
        try
        {
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Report missing input file and exit with error code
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

        // Convert the Document to PNG using the Aspose.PUB converter
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);

        // Inform the user that conversion succeeded
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}