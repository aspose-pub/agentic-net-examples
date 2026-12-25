// Title: Convert PUB images to BMP format using Aspose.PUB
// Description: Demonstrates how to locate PUB files in a directory, parse each with Aspose.PUB, and export them as BMP images.
// Category-Description: This example belongs to the Aspose.PUB file conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform proprietary PUB documents into common bitmap images. Typical scenarios include batch image processing, archival conversion, and preparing graphics for platforms that require BMP format. Developers often need to automate such conversions in bulk, handling errors gracefully while preserving file naming.
// Prompt: Process each PUB file in ImagesInput, parse, and convert to BMP using PubFactory.CreatePubConverter with PubExportFormats.Bmp, storing in BmpOutput.
// Tags: conversion, bmp, pub, aspose.pub, batch-processing, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts all PUB files in a source folder to BMP images using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Scans the input directory for PUB files, parses each file,
    /// and writes the resulting BMP image to the output directory.
    /// </summary>
    static void Main()
    {
        // Define input and output directories.
        const string inputDir = "ImagesInput";
        const string outputDir = "BmpOutput";

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Retrieve all PUB files from the input directory.
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputDir, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Unable to access input directory: {inputDir} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually.
        foreach (string inputPath in pubFiles)
        {
            Document document;
            try
            {
                // Create a parser for the current PUB file and parse its contents.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Build the output BMP file path using the original file name.
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDir, fileNameWithoutExt + ".bmp");

            // Convert the parsed document to BMP format and save it.
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Bmp);
        }
    }
}