// Title: Batch conversion of PUB files to PNG images
// Description: Demonstrates how to iterate over a directory of PUB documents, parse each with Aspose.Pub, and export them as individual PNG files.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform source PUB files into image formats. Typical scenarios include generating thumbnails, preparing assets for web display, or integrating PUB content into image‑based workflows. Developers frequently need batch processing scripts that read multiple documents, convert them, and store the results locally.
// Prompt: Convert all PUB files in a source directory to separate PNG outputs using a local .NET loop. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Png; save each PNG output locally.
// Tags: batch conversion, png, pub, aspose.pub, parser, converter, export

using System;
using System.IO;
using Aspose.Pub;

namespace PubToPngBatch
{
    /// <summary>
    /// Provides a console application that converts every PUB file in a given input folder
    /// to a PNG image saved in an output folder using Aspose.Pub APIs.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application. Performs directory preparation, file enumeration,
        /// parsing of each PUB document, and conversion to PNG format.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define source and destination directories.
            string sourceDir = "InputPubs";
            string outputDir = "OutputPngs";

            // Ensure the output directory exists.
            Directory.CreateDirectory(outputDir);

            string[] pubFiles;
            try
            {
                // Retrieve all PUB files from the source directory.
                pubFiles = Directory.GetFiles(sourceDir, "*.pub");
            }
            catch (IOException ex)
            {
                // Report directory access issues and terminate the program.
                Console.WriteLine($"Source directory not found or inaccessible: {sourceDir} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Process each PUB file individually.
            foreach (string inputPath in pubFiles)
            {
                // Build the output PNG file path based on the input file name.
                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + ".png");

                try
                {
                    // Create a parser for the current PUB file and parse it into a Document object.
                    IPubParser parser = PubFactory.CreateParser(inputPath);
                    Document document = parser.Parse();

                    // Create a converter and export the document to PNG format.
                    IPubConverter converter = PubFactory.CreatePubConverter();
                    converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);
                }
                catch (IOException ex)
                {
                    // Report processing errors for the current file and terminate.
                    Console.WriteLine($"Failed to process file: {inputPath} ({ex.Message})");
                    Environment.Exit(1);
                }
            }
        }
    }
}