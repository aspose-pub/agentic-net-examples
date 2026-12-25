// Title: Convert multiple PUB documents to TIFF images
// Description: Demonstrates how to batch‑convert local Aspose.PUB files into separate TIFF files while preserving the original filename stems.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform PUB documents into raster image formats. Typical scenarios include generating printable TIFFs from publisher files for archiving or downstream processing. Developers working with bulk document conversion can reuse this pattern for other output formats.
// Prompt: Convert a batch of local PUB files to separate TIFF files in a target folder, preserving each original filename stem.
// Tags: conversion, batch, tiff, pub, aspose.pub, ipubconverter, ipubparser

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates batch conversion of PUB files to TIFF images using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Converts each specified PUB file to a TIFF file in the output folder.
    /// </summary>
    static void Main()
    {
        // Define the list of input PUB files and the output directory.
        string[] inputFiles = new string[]
        {
            "Document1.pub",
            "Document2.pub",
            "Document3.pub"
        };
        string outputFolder = "ConvertedTiff";

        // Ensure the output directory exists (creates it if missing).
        Directory.CreateDirectory(outputFolder);

        // Create a single converter instance that will be reused for all files.
        IPubConverter converter = PubFactory.CreatePubConverter();

        // Process each input file individually.
        foreach (string inputPath in inputFiles)
        {
            Document document;
            try
            {
                // Parse the PUB file into a Document object.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Report missing or inaccessible input files and terminate the program.
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return; // Unreachable, but satisfies compiler flow analysis.
            }

            // Derive the output file name by preserving the original filename stem.
            string fileStem = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputFolder, fileStem + ".tiff");

            // Convert the parsed document to TIFF format and save it.
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
        }
    }
}