// Title: Parse PUB file, update comments metadata, and convert to PDF
// Description: Demonstrates loading a local .pub file, modifying its SummaryInfo comments in memory, and converting the document to a PDF file using Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use Document, SummaryInfo, and PubFactory classes for metadata manipulation and format conversion. Typical use cases include preparing publication files for distribution, updating document properties programmatically, and generating PDF outputs. Developers often need to read, edit, and export PUB files without persisting intermediate changes.
// Prompt: Parse a local PUB file and update Comments in memory using Document.SummaryInfo methods SetComments. Convert the document to PDF using PubFactory.CreatePdfConverter and ConvertToPdf, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub, pdf, conversion, metadata, summaryinfo

using System;
using System.IO;
using Aspose.Pub;

namespace PubToPdfExample
{
    /// <summary>
    /// Entry point for the Pub to PDF conversion example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Parses a PUB file, updates its comments metadata, and converts it to PDF.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths
            string inputPath = "example.pub";
            string outputPath = "example.pdf";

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

            // Update the document's Comments metadata in memory
            SummaryInfo newInfo = new SummaryInfo();
            newInfo.SetComments("Updated comments");
            document.SetSummaryInfo(newInfo);

            // Convert the Document to PDF and save the result
            IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
            pdfConverter.ConvertToPdf(document, outputPath);

            // Inform the user that conversion succeeded
            Console.WriteLine($"Conversion completed. PDF saved to {outputPath}");
        }
    }
}