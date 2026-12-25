// Title: Convert PUB catalog to SVG using Aspose.Pub
// Description: This example loads a Publisher (.pub) file, parses its content, and converts it to an SVG image.
// Category-Description: Demonstrates core Aspose.PUB operations such as parsing a document with IPubParser and converting it with IPubConverter. These examples belong to the document conversion category, showing how to transform Publisher files into web‑friendly formats (e.g., SVG, PNG, PDF). Developers often need to automate publishing workflows, extract graphics, or embed Publisher content in web pages.
// Prompt: Load catalog.pub, parse, and convert to SVG using PubFactory.CreatePubConverter with PubExportFormats.Svg, saving to OutputDir/catalog.svg.
// Tags: pub, conversion, svg, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the Pub to SVG conversion example.
/// </summary>
class Program
{
    /// <summary>
    /// Parses a .pub file and converts it to SVG, saving the result to the specified output directory.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "catalog.pub";
        string outputPath = Path.Combine("OutputDir", "catalog.svg");

        try
        {
            // Create a parser for the input .pub file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the document into an Aspose.Pub Document object
            Document document = parser.Parse();

            // Ensure the output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Create a converter and convert the document to SVG format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Svg);
        }
        catch (IOException ex)
        {
            // Handle missing input file or I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}