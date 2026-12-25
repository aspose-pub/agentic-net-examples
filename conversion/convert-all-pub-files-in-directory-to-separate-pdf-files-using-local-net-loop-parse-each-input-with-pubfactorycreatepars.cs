// Title: Convert PUB files to PDF in a directory
// Description: Demonstrates how to batch‑convert every .pub file in a folder to a separate PDF using Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB conversion series, showing how to parse Publisher documents with IPubParser, create a Document object, and transform it to PDF via IPdfConverter. Typical scenarios include automated document pipelines, archival processes, or bulk content migration where developers need to handle multiple PUB files programmatically.
// Prompt: Convert all PUB files in a directory to separate PDF files using a local .NET loop. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePdfConverter and ConvertToPdf; save each PDF output locally.
// Tags: pub, pdf, conversion, batch, aspose.pub, parser, pdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts every PUB file in a source folder to an individual PDF file
/// using Aspose.Pub's parser and PDF converter APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs directory preparation, enumerates PUB files,
    /// parses each file, converts it to PDF, and writes the result to the output folder.
    /// </summary>
    static void Main()
    {
        // Define input and output directories (relative to the executable location)
        string inputDirectory = "InputPubs";
        string outputDirectory = "OutputPdfs";

        // Ensure the output directory exists; create it if necessary
        Directory.CreateDirectory(outputDirectory);

        // Retrieve all files with a .pub extension from the input directory
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputDirectory, "*.pub");
        }
        catch (IOException ex)
        {
            // Report missing or inaccessible input directory and terminate the program
            Console.WriteLine($"Input directory not found: {inputDirectory} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually
        foreach (string inputPath in pubFiles)
        {
            // Build the corresponding PDF output path using the same base file name
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");

            try
            {
                // Create a parser for the current PUB file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document document = parser.Parse();

                // Create a PDF converter and convert the Document to a PDF file
                IPdfConverter converter = PubFactory.CreatePdfConverter();
                converter.ConvertToPdf(document, outputPath);
            }
            catch (IOException ex)
            {
                // Report errors related to the specific input file and terminate the program
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}