// Title: Convert PUB document to PDF using Aspose.PUB
// Description: Demonstrates reading input and output file paths from environment variables, parsing a PUB file, and converting it to PDF.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing how to use PubFactory, IPubParser, and IPdfConverter to transform PUB files into PDF format. Typical use cases include batch processing of publishing documents in automated pipelines or desktop utilities. Developers often need to read files, handle missing configuration, and generate PDFs programmatically.
// Prompt: Read input PUB and output PDF paths from environment variables in a local .NET application; fail if either is missing. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePdfConverter and ConvertToPdf; save each PDF output locally.
// Tags: pub, pdf, conversion, aspose.pub, environment-variables

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the PUB to PDF conversion example.
/// </summary>
class Program
{
    /// <summary>
    /// Reads input and output paths from environment variables, parses the PUB document, and converts it to PDF.
    /// Exits with code 1 if required variables are missing or if file reading fails.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Retrieve the input PUB file path from the environment.
        string inputPath = Environment.GetEnvironmentVariable("INPUT_PUB_PATH");
        // Retrieve the desired output PDF file path from the environment.
        string outputPath = Environment.GetEnvironmentVariable("OUTPUT_PDF_PATH");

        // Validate that the input path variable is set.
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            Console.WriteLine("Environment variable INPUT_PUB_PATH is not set.");
            Environment.Exit(1);
        }

        // Validate that the output path variable is set.
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            Console.WriteLine("Environment variable OUTPUT_PDF_PATH is not set.");
            Environment.Exit(1);
        }

        Document document;
        try
        {
            // Create a parser for the specified PUB file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object.
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle file read errors and exit.
            Console.WriteLine($"Failed to read input file '{inputPath}': {ex.Message}");
            Environment.Exit(1);
            return; // Unreachable, but required for compiler flow analysis.
        }

        // Create a PDF converter instance.
        IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
        // Convert the parsed document to PDF and save it to the output path.
        pdfConverter.ConvertToPdf(document, outputPath);
    }
}