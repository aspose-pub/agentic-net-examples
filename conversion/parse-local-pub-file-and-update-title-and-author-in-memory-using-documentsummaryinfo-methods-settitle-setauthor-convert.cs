// Title: Update PUB metadata and convert to TIFF
// Description: Demonstrates parsing a PUB file, modifying its Title and Author metadata in memory, and converting the document to a TIFF image.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use Document.SummaryInfo for metadata manipulation and PubFactory's conversion API (IPubParser, IPubConverter) to export PUB content to image formats such as TIFF. Developers working with publishing workflows often need to adjust document properties programmatically before rendering or archiving the files.
// Prompt: Parse a local PUB file and update Title and Author in memory using Document.SummaryInfo methods SetTitle, SetAuthor. Convert the document to TIFF using PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Tiff, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub, metadata, tiff, conversion, summaryinfo, aspnet

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates updating PUB document metadata and converting the document to TIFF format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses a PUB file, updates its Title and Author, and saves a TIFF version.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "sample.pub";
        string outputPath = "sample.tiff";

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

        // Update the document's metadata in memory.
        document.SummaryInfo.SetTitle("New Title");
        document.SummaryInfo.SetAuthor("New Author");

        // Create a converter and convert the document to TIFF format, saving to the output path.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);

        // Inform the user that conversion has completed.
        Console.WriteLine($"Conversion completed. Output saved to {outputPath}");
    }
}