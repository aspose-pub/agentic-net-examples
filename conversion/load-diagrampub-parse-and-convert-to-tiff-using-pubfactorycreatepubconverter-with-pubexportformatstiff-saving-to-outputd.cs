// Title: Convert PUB diagram to TIFF using Aspose.PUB
// Description: Demonstrates loading a .pub file, parsing it, and converting the content to a TIFF image saved to an output directory.
// Category-Description: This example belongs to the Aspose.PUB document conversion category. It shows how to use the PubFactory to create an IPubParser for reading a Publisher file and an IPubConverter to export the parsed document to a raster image format such as TIFF. Developers working with Aspose.PUB often need to programmatically transform .pub files into image or PDF formats for reporting, archiving, or preview purposes.
// Prompt: Load diagram.pub, parse, and convert to TIFF using PubFactory.CreatePubConverter with PubExportFormats.Tiff, saving to OutputDir/diagram.tiff.
// Tags: pub, conversion, tiff, parser, converter, aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a Publisher (.pub) file and converts it to a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input .pub file and the output TIFF path.
        string inputPath = "diagram.pub";
        string outputPath = Path.Combine("OutputDir", "diagram.tiff");

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing input file or read errors.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter and export the parsed document to TIFF format.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
    }
}