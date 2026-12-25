// Title: Convert PUB files to PDF in a console application
// Description: Demonstrates how to read all PUB files from a directory, parse them with Aspose.Pub, and save each as a PDF using the PDF converter.
// Category-Description: This example belongs to the Aspose.PUB batch processing category, illustrating the use of PubFactory, IPubParser, Document, and IPdfConverter to automate conversion of multiple Publisher documents. Typical scenarios include server‑side document pipelines, migration tools, or any application that needs to generate PDFs from a collection of PUB files. Developers often need to enumerate files, parse each document, and export to PDF in a single run.
// Prompt: In a local .NET console application, accept an input directory argument and convert every contained PUB file to a separate PDF file. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePdfConverter and ConvertToPdf; save each PDF output locally.
// Tags: pub, pdf, conversion, batch, aspose.pub, console, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the console application that batch‑converts PUB files to PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Scans the input directory for *.pub files, parses each with Aspose.Pub, and writes a PDF for each file to the output directory.
    /// </summary>
    static void Main()
    {
        // Define source and destination folders (can be changed or passed as arguments).
        string inputDirectory = "InputPubFiles";
        string outputDirectory = "OutputPdfFiles";

        // Ensure the output folder exists so PDF files can be written.
        Directory.CreateDirectory(outputDirectory);

        string[] pubFiles;
        try
        {
            // Retrieve all PUB files from the input directory.
            pubFiles = Directory.GetFiles(inputDirectory, "*.pub");
        }
        catch (IOException ex)
        {
            // Report missing or inaccessible input directory and terminate.
            Console.WriteLine($"Input directory not found: {inputDirectory} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually.
        foreach (string pubPath in pubFiles)
        {
            Document document;
            try
            {
                // Create a parser for the current PUB file and parse it into a Document object.
                IPubParser parser = PubFactory.CreateParser(pubPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Report missing or unreadable PUB file and terminate.
                Console.WriteLine($"Input file not found: {pubPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Build the output PDF file name based on the source file name.
            string pdfFileName = Path.GetFileNameWithoutExtension(pubPath) + ".pdf";
            string pdfPath = Path.Combine(outputDirectory, pdfFileName);

            // Convert the parsed Document to PDF and save it to the output path.
            IPdfConverter converter = PubFactory.CreatePdfConverter();
            converter.ConvertToPdf(document, pdfPath);
        }
    }
}