// Title: Convert PUB to PNG using Aspose.PUB
// Description: Demonstrates how to load a PUB file from an absolute path, convert it to PNG format, and save the result locally.
// Category-Description: This example belongs to the Aspose.PUB file conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform PUB documents into image formats. Typical use cases include generating preview images or thumbnails for publishing workflows. Developers often need to programmatically convert PUB files to PNG for web display or further processing.
// Prompt: Convert a PUB file specified by an absolute input path to PNG. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Png; save each PNG output locally.
// Tags: pub conversion png aspose.pub parser converter exportformats

using System;
using System.IO;
using Aspose.Pub;

namespace PubToPngConverter
{
    /// <summary>
    /// Provides a console application that converts a PUB document to a PNG image using Aspose.PUB.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application. Reads a PUB file, converts it to PNG, and writes the output file.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Absolute paths for input PUB file and output PNG file
            string inputPath = @"C:\absolute\path\to\input.pub";
            string outputPath = @"C:\absolute\path\to\output.png";

            Document document;
            try
            {
                // Create a parser for the input PUB file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing or inaccessible input file
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Create a converter instance
            IPubConverter converter = PubFactory.CreatePubConverter();

            // Convert the Document to PNG format and save it to the specified output path
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);
        }
    }
}