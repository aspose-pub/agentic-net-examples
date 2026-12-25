// Title: Batch convert PUB files to PNG images
// Description: This example shows how to process a collection of PUB documents located in a folder, parse each file, and export it as a PNG image using Aspose.PUB.
// Category-Description: Aspose.PUB provides APIs for working with Microsoft Publisher files. This example belongs to the “Parsing and Conversion” category, demonstrating the use of PubFactory.CreateParser, PubFactory.CreatePubConverter, and PubExportFormats to transform documents into image formats. Typical scenarios include batch image extraction, thumbnail generation, and content migration for web publishing.
// Prompt: Batch process PUB files in BatchInput, parse each, and export to PNG using PubFactory.CreatePubConverter with PubExportFormats.Png, saving to BatchOutput.
// Tags: batch, pub, png, conversion, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

namespace BatchPubToPng
{
    /// <summary>
    /// Entry point for the batch PUB to PNG conversion example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Scans the input folder for *.pub files, parses each document, and converts it to a PNG image saved in the output folder.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Input folder containing PUB files
            string inputDir = "BatchInput";
            // Output folder for generated PNG files
            string outputDir = "BatchOutput";

            // Verify that the input directory exists
            if (!Directory.Exists(inputDir))
            {
                Console.WriteLine($"Input directory not found: {inputDir}");
                Environment.Exit(1);
            }

            // Ensure the output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Retrieve all PUB files from the input directory
            string[] pubFiles = Directory.GetFiles(inputDir, "*.pub");

            // Process each PUB file individually
            foreach (string inputPath in pubFiles)
            {
                // Build the output PNG file path using the same base name
                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + ".png");

                try
                {
                    // Create a parser for the current PUB file
                    IPubParser parser = PubFactory.CreateParser(inputPath);
                    // Parse the document into an in‑memory representation
                    Document document = parser.Parse();

                    // Create a converter and export the document as PNG
                    IPubConverter converter = PubFactory.CreatePubConverter();
                    converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);
                }
                catch (IOException ex)
                {
                    // Report any I/O errors and abort the batch
                    Console.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
                    Environment.Exit(1);
                }
            }
        }
    }
}