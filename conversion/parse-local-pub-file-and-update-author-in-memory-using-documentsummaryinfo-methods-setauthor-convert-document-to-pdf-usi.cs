// Title: Parse PUB file, update author metadata, and convert to PDF
// Description: Demonstrates loading a local .pub file, modifying its author metadata in memory, and exporting it as a PDF document.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use Document, SummaryInfo, IPubParser, and IPdfConverter classes. Typical use cases include reading Publisher files, editing metadata, and converting to other formats such as PDF. Developers often need to manipulate document properties before conversion without persisting changes to the original file.
// Prompt: Parse a local PUB file and update Author in memory using Document.SummaryInfo methods SetAuthor. Convert the document to PDF using PubFactory.CreatePdfConverter and ConvertToPdf, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub, metadata, author, pdf conversion, aspose.pub, document, summaryinfo, ipdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a PUB file, updates its author metadata, and converts it to PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the PUB document, modifies the author, and saves a PDF copy.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "input.pub";
        string outputPath = "output.pdf";

        Document document;
        try
        {
            // Create a parser for the specified PUB file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Update the author metadata in the document's SummaryInfo
        document.SummaryInfo.SetAuthor("New Author");

        // Create a PDF converter and convert the document to PDF
        IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
        pdfConverter.ConvertToPdf(document, outputPath);

        // Inform the user that conversion succeeded
        Console.WriteLine($"Conversion completed. PDF saved to {outputPath}");
    }
}