// Title: Convert PUB to PDF with explicit .pdf extension
// Description: Demonstrates how to load a PUB document using Aspose.Pub, convert it to PDF, and save the result with a .pdf extension.
// Category-Description: This example belongs to the Aspose.PUB conversion series, illustrating the use of PubFactory to create a parser and a PDF converter. Typical scenarios include batch converting PUB files to PDF for archiving or distribution. Developers often need to parse PUB content and generate PDF outputs using IPubParser, Document, and IPdfConverter classes.
// Prompt: Convert a PUB file to PDF with an explicit .pdf output extension. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePdfConverter and ConvertToPdf; save each PDF output locally.
// Tags: pub, pdf, conversion, aspose.pub, parser, pdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a PUB file to PDF using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and converts it to a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file and the desired PDF output file.
        string inputPath = "example.pub";
        string outputPath = "example.pdf";

        Document document;
        try
        {
            // Create a parser for the input PUB file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object.
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle the case where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a PDF converter using the factory.
        IPdfConverter converter = PubFactory.CreatePdfConverter();
        // Convert the parsed Document to PDF and save it to the specified path.
        converter.ConvertToPdf(document, outputPath);
        // Inform the user that the conversion has completed successfully.
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}