// Title: Convert multiple PUB documents to PDF using Aspose.Pub
// Description: Demonstrates how to enumerate PUB files in a folder, parse each with Aspose.Pub's parser, and generate PDF files using the PDF converter.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating the use of PubFactory to create parsers (IPubParser) and PDF converters (IPdfConverter). Typical scenarios include batch conversion of publisher files to PDF for archiving, sharing, or further processing. Developers often need to automate such conversions in server‑side or CI pipelines.
// Prompt: Iterate over all PUB files in InputFolder, parse each, and convert to PDF using PubFactory.CreatePdfConverter, saving to OutputFolder.
// Tags: pub, pdf, conversion, batch, aspose.pub, parser, pdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Program that batch converts PUB files to PDF using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans the input directory for *.pub files, parses each file, and writes a PDF to the output directory.
    /// </summary>
    static void Main()
    {
        // Define source and destination folders
        string inputFolder = "InputFolder";
        string outputFolder = "OutputFolder";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        string[] pubFiles;
        try
        {
            // Retrieve all PUB files from the input folder
            pubFiles = Directory.GetFiles(inputFolder, "*.pub");
        }
        catch (IOException ex)
        {
            // Report folder access issues and terminate the program
            Console.WriteLine($"Input folder not found or inaccessible: {inputFolder} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually
        foreach (string inputPath in pubFiles)
        {
            try
            {
                // Create a parser for the current PUB file
                IPubParser parser = PubFactory.CreateParser(inputPath);
                // Parse the file into a Document object
                Document document = parser.Parse();

                // Create a PDF converter instance
                IPdfConverter converter = PubFactory.CreatePdfConverter();

                // Build the output PDF file path
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".pdf";
                string outputPath = Path.Combine(outputFolder, outputFileName);

                // Perform the conversion and save the PDF
                converter.ConvertToPdf(document, outputPath);
            }
            catch (IOException ex)
            {
                // Report file-specific errors and terminate the program
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}