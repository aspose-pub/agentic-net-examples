// Title: Convert PUB to PDF with timestamped filename
// Description: Demonstrates how to load a Microsoft Publisher (.pub) file using Aspose.Pub, convert it to PDF, and save the result with a unique timestamped filename to prevent overwriting existing files.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, Document, and IPdfConverter classes. Typical use cases include batch processing of Publisher files, automated report generation, and archiving documents in PDF format. Developers often need to programmatically convert PUB files to PDF while ensuring each output file is uniquely named.
// Prompt: Convert a PUB file to PDF and store the result using a timestamped filename to avoid overwrites.
// Tags: pub conversion pdf timestamp filename aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Program demonstrating PUB to PDF conversion using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs the conversion.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the input PUB file path.
        string inputPath = "example.pub";

        // Generate a timestamp string to create a unique output filename.
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

        // Build the output PDF path using the timestamp to avoid overwrites.
        string outputPath = $"example_{timestamp}.pdf";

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
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a PDF converter instance.
        IPdfConverter converter = PubFactory.CreatePdfConverter();
        // Convert the Document to PDF and save it to the output path.
        converter.ConvertToPdf(document, outputPath);

        // Inform the user that conversion succeeded.
        Console.WriteLine($"Conversion successful. PDF saved to: {outputPath}");
    }
}