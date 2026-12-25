// Title: Convert PUB files to MHTML using Aspose.Pub
// Description: Demonstrates how to iterate through a folder of PUB web‑archive files, parse each with Aspose.Pub, and export the content to MHTML format.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform web‑archive files into web‑friendly formats. Typical scenarios include archiving, content migration, and preview generation where developers need to convert legacy PUB files to modern formats like MHTML. The code illustrates common steps such as directory handling, file enumeration, parsing, and format‑specific conversion.
// Prompt: Iterate over PUB files in WebArchiveInput, parse each, and export to MHTML using PubFactory.CreatePubConverter with PubExportFormats.Mhtml, saving in MhtmlOutput.
// Tags: pub, mhtml, conversion, parser, converter, aspose.pub, export

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Program that converts all PUB files in a source directory to MHTML files in a destination directory.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans the input folder, parses each PUB file, and writes an MHTML file to the output folder.
    /// </summary>
    static void Main()
    {
        // Define input and output directories
        string inputDir = "WebArchiveInput";
        string outputDir = "MhtmlOutput";

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Retrieve all PUB files from the input directory
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputDir, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error accessing input directory: {inputDir} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file
        foreach (string inputPath in pubFiles)
        {
            // Build output file path with .mhtml extension
            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDir, fileName + ".mhtml");

            try
            {
                // Parse the PUB file into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document document = parser.Parse();

                // Convert the Document to MHTML format and save
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Mhtml);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}