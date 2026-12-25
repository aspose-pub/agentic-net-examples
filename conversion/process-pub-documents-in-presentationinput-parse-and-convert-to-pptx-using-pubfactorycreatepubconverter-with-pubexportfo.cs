// Title: Convert PUB presentations to PPTX using Aspose.Pub
// Description: Demonstrates how to read PUB files from a folder, parse them with Aspose.Pub, and convert each to PPTX format.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, and IPubConverter to transform Publisher files into PowerPoint presentations. Typical use cases include batch processing of presentation assets for migration or compatibility, where developers need to automate conversion to PPTX for further editing or distribution. It illustrates common patterns developers employ when working with Aspose.PUB APIs for large‑scale format conversion.
// Prompt: Process PUB documents in PresentationInput, parse, and convert to PPTX using PubFactory.CreatePubConverter with PubExportFormats.Pptx, storing results in PptxFolder.
// Tags: conversion, pub, pptx, parser, converter, batch-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the PUB to PPTX conversion example.
/// </summary>
class Program
{
    /// <summary>
    /// Main method that processes PUB files, parses them, and converts to PPTX.
    /// </summary>
    static void Main()
    {
        // Define input and output directories
        string inputFolder = "PresentationInput";
        string outputFolder = "PptxFolder";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Retrieve all PUB files from the input folder
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputFolder, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input folder not found: {inputFolder} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually
        foreach (string inputPath in pubFiles)
        {
            Document document;
            try
            {
                // Create a parser for the current PUB file and parse its content
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Build the output PPTX file path
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pptx");

            // Convert the parsed document to PPTX format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Pptx);
        }
    }
}