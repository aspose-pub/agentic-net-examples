// Title: Convert PUB files to TIFF using Aspose.PUB
// Description: Demonstrates scanning a folder for .pub files, parsing each with Aspose.PUB, and converting them to TIFF images saved in an output directory.
// Category-Description: This example belongs to the Aspose.PUB batch processing category, showcasing how to work with the PubFactory, IPubParser, IPubConverter, and PubExportFormats classes. Typical use cases include bulk conversion of scanned document archives to image formats for downstream processing or archival. Developers often need to enumerate files, parse document structures, and export them to common image formats such as TIFF.
// Prompt: Loop through PUB files in ScanFolder, parse, and convert to TIFF via PubFactory.CreatePubConverter with PubExportFormats.Tiff, saving to TiffResults.
// Tags: pub, conversion, tiff, batch, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Sample program that converts all PUB files in a source folder to TIFF images using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Scans the input folder, parses each PUB file, and writes a TIFF file to the output folder.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define source and destination folders.
        string scanFolder = "ScanFolder";
        string tiffResults = "TiffResults";

        // Ensure the output directory exists.
        Directory.CreateDirectory(tiffResults);

        // Retrieve all PUB files from the source folder.
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(scanFolder, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error accessing scan folder: {scanFolder} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually.
        foreach (string inputPath in pubFiles)
        {
            Document document;
            try
            {
                // Create a parser for the current file and parse its contents.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found or cannot be read: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Build the output TIFF file path.
            string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".tiff";
            string outputPath = Path.Combine(tiffResults, outputFileName);

            // Convert the parsed document to TIFF format.
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
        }
    }
}