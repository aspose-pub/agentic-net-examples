// Title: Update PUB document title in memory and convert to PDF
// Description: Demonstrates parsing a local PUB file, modifying its title via SummaryInfo, and converting the document to PDF using Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB document manipulation category, showcasing how to work with the Document, SummaryInfo, and conversion APIs. Typical use cases include updating metadata such as title, author, or subject before exporting to other formats like PDF. Developers often need to adjust in‑memory properties without affecting the original file and then generate a new output file.
// Prompt: Parse a local PUB file and update Title in memory using Document.SummaryInfo methods SetTitle. Convert the document to PDF using PubFactory.CreatePdfConverter and ConvertToPdf, saving the output stream to a file. Do not assume in‑memory metadata changes are embedded in the exported result.
// Tags: pub, metadata, title, pdf, conversion, aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a PUB file, updates its title metadata in memory,
/// and converts the document to PDF using Aspose.PUB APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs parsing, metadata update, and conversion.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file and the desired PDF output file.
        string inputPath = "input.pub";
        string outputPath = "output.pdf";

        Document document;
        try
        {
            // Create a parser for the specified PUB file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle the case where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a new SummaryInfo instance and set a new title.
        var newInfo = new SummaryInfo();
        newInfo.SetTitle("New Title");

        // Apply the updated SummaryInfo to the parsed document.
        document.SetSummaryInfo(newInfo);

        // Create a PDF converter and convert the document to PDF, saving to the output path.
        IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
        pdfConverter.ConvertToPdf(document, outputPath);
    }
}