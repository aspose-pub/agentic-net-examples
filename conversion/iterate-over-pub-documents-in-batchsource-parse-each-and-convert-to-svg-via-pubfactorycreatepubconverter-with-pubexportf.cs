// Title: Batch conversion of PUB documents to SVG using Aspose.Pub
// Description: Demonstrates how to enumerate PUB files in a directory, parse each with Aspose.Pub, and export them as SVG images.
// Category-Description: This example belongs to the Aspose.PUB batch processing category, showcasing how to work with the PubFactory, IPubParser, IPubConverter, and PubExportFormats classes to convert multiple PUB documents. Typical use cases include automated document rendering pipelines, bulk format conversion, and preparing graphics for web display. Developers often need to iterate over source files, parse them into Document objects, and export them to various formats such as SVG, PNG, or PDF.
// Prompt: Iterate over PUB documents in BatchSource, parse each, and convert to SVG via PubFactory.CreatePubConverter with PubExportFormats.Svg, saving to SvgFolder.
// Tags: batch, conversion, pub, svg, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Provides an entry point for batch converting PUB documents to SVG format.
/// </summary>
class Program
{
    /// <summary>
    /// Scans the BatchSource folder for *.pub files, parses each document, and saves it as an SVG file in the SvgFolder.
    /// </summary>
    static void Main()
    {
        // Define source folder containing PUB files and target folder for SVG output
        string batchSource = "BatchSource";
        string svgFolder = "SvgFolder";

        // Ensure the output directory exists (creates it if missing)
        Directory.CreateDirectory(svgFolder);

        string[] pubFiles;
        try
        {
            // Retrieve all PUB files from the source directory
            pubFiles = Directory.GetFiles(batchSource, "*.pub");
        }
        catch (IOException ex)
        {
            // Report missing or inaccessible input directory and terminate the program
            Console.WriteLine($"Input directory not found: {batchSource} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually
        foreach (string pubPath in pubFiles)
        {
            try
            {
                // Create a parser for the current PUB file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(pubPath);
                Document document = parser.Parse();

                // Create a converter capable of exporting to various formats
                IPubConverter converter = PubFactory.CreatePubConverter();

                // Build the output SVG file path using the original file name
                string outputPath = Path.Combine(svgFolder, Path.GetFileNameWithoutExtension(pubPath) + ".svg");

                // Convert the parsed document to SVG format and save it
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Svg);
            }
            catch (IOException ex)
            {
                // Log any errors encountered while processing a specific file and abort the batch
                Console.WriteLine($"Error processing file '{pubPath}': {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}