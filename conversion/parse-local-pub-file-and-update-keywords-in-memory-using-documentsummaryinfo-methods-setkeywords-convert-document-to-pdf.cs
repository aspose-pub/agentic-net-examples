// Title: Parse PUB file, update keywords, and convert to PDF
// Description: This example loads a local .pub file, updates its SummaryInfo keywords in memory, and then converts the document to a PDF file.
// Category-Description: Demonstrates core Aspose.PUB operations such as parsing a PUB document with IPubParser, accessing and modifying Document.SummaryInfo, and converting to PDF using PubFactory.CreatePdfConverter. These APIs are commonly used for document migration, metadata management, and format conversion in publishing workflows.
// Prompt: Parse a local PUB file and update Keywords in memory using Document.SummaryInfo methods SetKeywords. Convert the document to PDF using PubFactory.CreatePdfConverter and ConvertToPdf, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub parsing, keywords, pdf conversion, aspose.pub, document summaryinfo

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates parsing a PUB file, updating its keywords, and converting it to PDF using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the PUB document, sets keywords, and writes a PDF file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "input.pub";
        string outputPath = "output.pdf";

        Document document;
        try
        {
            // Parse the PUB file using a parser created by the factory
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

        // Update the document's summary information keywords in memory
        document.SummaryInfo.SetKeywords("example, keywords");

        // Create a PDF converter and convert the document to PDF, saving to the specified path
        IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
        pdfConverter.ConvertToPdf(document, outputPath);

        // Notify the user that conversion has completed
        Console.WriteLine($"Conversion completed. PDF saved to {outputPath}");
    }
}