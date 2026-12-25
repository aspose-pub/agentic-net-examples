// Title: Convert PUB document to TIFF with updated title metadata
// Description: Demonstrates parsing a local PUB file, reading and modifying its title metadata in memory, and exporting the document as a TIFF image using Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use IPubParser, Document.SummaryInfo, and IPubConverter to manipulate PUB files and convert them to raster formats. Typical use cases include batch conversion, metadata normalization, and preparing printable images. Developers often need to read or edit document properties before exporting to formats like TIFF, PNG, or JPEG.
// Prompt: Parse a local PUB file, read its metadata, call Document.SummaryInfo.SetTitle to update the title in memory, and convert the document to TIFF with PubFactory.CreatePubConverter and PubExportFormats.Tiff. Persist the TIFF output; do not assume metadata edits propagate to the exported image.
// Tags: pub, conversion, tiff, metadata, summaryinfo, parser, converter

using System;
using System.IO;
using Aspose.Pub;

namespace PubToTiffExample
{
    /// <summary>
    /// Example program that parses a PUB file, updates its title metadata, and converts it to a TIFF image.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Performs parsing, metadata update, and conversion.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths
            string inputPath = "document.pub";
            string outputPath = "document.tiff";

            Document document;
            try
            {
                // Create a parser for the PUB file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing or inaccessible input file
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Read the existing title from the document's summary information (optional)
            string originalTitle = document.SummaryInfo.Title;
            Console.WriteLine($"Original Title: {originalTitle}");

            // Update the title in memory; this does not affect the exported image metadata
            document.SummaryInfo.SetTitle("New Title");

            // Convert the document to TIFF format using the PUB converter
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);

            // Inform the user that the TIFF file has been saved
            Console.WriteLine($"TIFF saved to: {outputPath}");
        }
    }
}