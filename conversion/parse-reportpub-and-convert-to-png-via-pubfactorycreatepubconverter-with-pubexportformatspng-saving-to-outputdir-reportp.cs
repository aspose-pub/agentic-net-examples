// Title: Convert PUB document to PNG image using Aspose.PUB
// Description: This example parses a .pub file and converts it to a PNG image, demonstrating basic file conversion with Aspose.PUB.
// Category-Description: Shows how to work with Aspose.PUB's core conversion APIs. It uses PubFactory to create an IPubParser for reading a PUB document and an IPubConverter to export the document to PNG via PubExportFormats. Typical scenarios include generating image previews of Publisher files or batch converting documents for web display. Developers often need these patterns when integrating PUB handling into automated workflows.
// Prompt: Parse report.pub and convert to PNG via PubFactory.CreatePubConverter with PubExportFormats.Png, saving to OutputDir/report.png.
// Tags: conversion, png, pub, aspose.pub, ipubparser, ipubconverter, pubfactory

using System;
using System.IO;
using Aspose.Pub;

namespace PubToPngConverter
{
    /// <summary>
    /// Demonstrates parsing a .pub file and converting it to a PNG image using Aspose.PUB.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Reads a PUB file, creates the output directory, parses the document,
        /// and converts it to PNG format.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output paths
            string inputPath = "report.pub";
            string outputDir = "OutputDir";
            string outputPath = Path.Combine(outputDir, "report.png");

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            Document document;
            try
            {
                // Create a parser for the input PUB file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing input file or read errors
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Create a converter and export the document to PNG format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);
        }
    }
}