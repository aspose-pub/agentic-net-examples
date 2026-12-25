// Title: Parse PUB file, update comments, and convert to TIFF
// Description: Demonstrates loading a local PUB document, modifying its SummaryInfo comments in memory, and exporting the content as a TIFF image.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use Document, SummaryInfo, PubFactory, IPubParser, and IPubConverter classes. Typical use cases include extracting, editing metadata, and converting PUB files to raster formats such as TIFF for archival or printing. Developers often need to manipulate metadata without affecting the visual output and then export the document to a different format.
// Prompt: Parse a local PUB file and update Comments in memory using Document.SummaryInfo methods SetComments. Convert the document to TIFF using PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Tiff, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: parsing, metadata, tiff, conversion, aspose.pub, summaryinfo, pubconverter

using System;
using System.IO;
using Aspose.Pub;

namespace PubConvertExample
{
    /// <summary>
    /// Entry point for the PUB to TIFF conversion example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Loads a PUB file, updates its comments, and converts it to a TIFF image.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths.
            string inputPath = "example.pub";
            string outputPath = "example.tiff";

            Document document;
            try
            {
                // Create a parser for the input PUB file and parse it into a Document object.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing or inaccessible input file.
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Update the document's SummaryInfo comments in memory.
            document.SummaryInfo.SetComments("Updated comments");

            // Create a converter and export the document to TIFF format.
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);

            // Inform the user that conversion has completed.
            Console.WriteLine($"Conversion completed. TIFF saved to {outputPath}");
        }
    }
}