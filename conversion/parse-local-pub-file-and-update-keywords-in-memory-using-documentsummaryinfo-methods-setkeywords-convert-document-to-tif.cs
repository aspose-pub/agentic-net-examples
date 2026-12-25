// Title: Update PUB document keywords and convert to TIFF
// Description: Demonstrates parsing a local PUB file, modifying its SummaryInfo keywords in memory, and converting the document to a TIFF image.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use Document, SummaryInfo, PubFactory, and conversion APIs. Typical use cases include programmatically updating metadata and exporting PUB files to image formats such as TIFF for archival or printing. Developers often need to manipulate document properties before conversion without persisting changes to the original file.
// Prompt: Parse a local PUB file and update Keywords in memory using Document.SummaryInfo methods SetKeywords. Convert the document to TIFF using PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Tiff, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub,metadata,keywords,conversion,tiff,aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates parsing a PUB file, updating its keywords, and converting it to TIFF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB, sets keywords, and writes a TIFF output.
    /// </summary>
    static void Main()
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

        // Create a new SummaryInfo instance and set the Keywords property
        var summaryInfo = new SummaryInfo();
        summaryInfo.SetKeywords("example, keywords");

        // Attach the updated SummaryInfo to the Document
        document.SetSummaryInfo(summaryInfo);

        // Create a converter and convert the Document to TIFF format, saving to the output path
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);

        // Inform the user that conversion has completed
        Console.WriteLine($"Conversion completed. Output saved to {outputPath}");
    }
}