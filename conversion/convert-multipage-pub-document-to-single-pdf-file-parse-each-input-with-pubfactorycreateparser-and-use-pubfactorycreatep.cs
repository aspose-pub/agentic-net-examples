// Title: Convert multi-page PUB document to a single PDF
// Description: Demonstrates how to parse a PUB file using Aspose.Pub and convert it to a PDF in one step.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, and IPdfConverter to transform Publisher files into PDF format. Typical use cases include batch processing of publications, archiving, and generating printable PDFs. Developers often need to load a PUB document, parse its content, and export it to PDF for distribution or further processing.
// Prompt: Convert a multi-page PUB document to a single PDF file. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePdfConverter and ConvertToPdf; save each PDF output locally.
// Tags: pub conversion pdf aspose.pub ipubparser ipdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a PUB file to PDF using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB document and writes a PDF file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.pub";
        string outputPath = "output.pdf";

        try
        {
            // Create a parser for the PUB file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the document into an Aspose.Pub Document object
            Document document = parser.Parse();

            // Create a PDF converter instance
            IPdfConverter converter = PubFactory.CreatePdfConverter();
            // Convert the parsed document to PDF and save it locally
            converter.ConvertToPdf(document, outputPath);

            // Inform the user that conversion succeeded
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be found or accessed
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}