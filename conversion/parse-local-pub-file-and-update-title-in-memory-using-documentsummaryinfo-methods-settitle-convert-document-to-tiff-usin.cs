// Title: Convert PUB to TIFF with updated title metadata
// Description: Demonstrates parsing a local PUB file, updating its title in memory via Document.SummaryInfo, and converting the document to a TIFF image using Aspose.PUB APIs.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to work with Document, SummaryInfo, and conversion classes such as PubFactory, IPubParser, and IPubConverter. Typical use cases include extracting content from Publisher files, adjusting metadata, and exporting to image formats for archival or preview purposes. Developers often need to modify in‑memory metadata before exporting, while understanding that some exporters may not embed those changes.
// Prompt: Parse a local PUB file and update Title in memory using Document.SummaryInfo methods SetTitle. Convert the document to TIFF using PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Tiff, saving the output stream to a file. Do not assume in‑memory metadata changes are embedded in the exported result.
// Tags: pub, tiff, conversion, metadata, summaryinfo, aspose.pub

using System;
using System.IO;
using Aspose.Pub;

namespace PubToTiff
{
    /// <summary>
    /// Entry point for the PubToTiff example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Parses a PUB file, updates its title metadata, and converts it to a TIFF image.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths
            string inputPath = "sample.pub";
            string outputPath = "sample.tiff";

            Document document;
            try
            {
                // Create a parser for the input PUB file and parse it into a Document object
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

            // Update the document's title metadata in memory
            document.SummaryInfo.SetTitle("New Title");

            // Create a converter and export the document to TIFF format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);

            // Inform the user that conversion succeeded
            Console.WriteLine($"Conversion completed. Output saved to {outputPath}");
        }
    }
}