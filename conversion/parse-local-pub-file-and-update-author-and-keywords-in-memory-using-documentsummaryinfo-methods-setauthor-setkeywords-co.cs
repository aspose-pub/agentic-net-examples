// Title: Update PUB metadata and convert to PDF
// Description: Demonstrates loading a PUB file, modifying its author and keywords in memory, and converting it to a PDF file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use Document.SummaryInfo for metadata manipulation and PubFactory's PDF conversion API. Typical use cases include batch updating document properties before exporting to PDF, a common requirement for publishing workflows. Developers often need to read, modify, and export PUB files while handling metadata separately.
// Prompt: Parse a local PUB file and update Author and Keywords in memory using Document.SummaryInfo methods SetAuthor, SetKeywords. Convert the document to PDF using PubFactory.CreatePdfConverter and ConvertToPdf, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub, metadata, pdf conversion, aspose.pub, summaryinfo

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates parsing a PUB file, updating its metadata, and converting it to PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the PUB document, sets author and keywords, and writes a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file and the output PDF file paths.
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
            // Handle cases where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Update the document's metadata in memory.
        document.SummaryInfo.SetAuthor("New Author");
        document.SummaryInfo.SetKeywords("keyword1; keyword2");

        // Create a PDF converter and convert the document to a PDF file.
        IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
        pdfConverter.ConvertToPdf(document, outputPath);

        // Notify the user that the PDF has been saved.
        Console.WriteLine($"PDF saved to {outputPath}");
    }
}