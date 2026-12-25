// Title: Convert PUB to PNG using Aspose.PUB
// Description: Demonstrates how to load a Microsoft Publisher (.pub) file, convert it to a PNG image, and save it in a designated graphics folder.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, and IPubConverter to transform Publisher documents into raster image formats. Typical use cases include generating preview images, thumbnails, or exporting content for web display. Developers often need to programmatically convert PUB files to PNG, JPEG, or other image types for reporting or publishing workflows.
// Prompt: Convert a PUB file to PNG and save the image in a graphics directory with a descriptive name.
// Tags: conversion, pub, png, aspose.pub, image-export

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Publisher file to PNG using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads a .pub file, converts it to PNG, and writes the output to a graphics folder.
    /// </summary>
    static void Main()
    {
        // Define input PUB file and output directory/filename.
        string inputPath = "example.pub";
        string outputDir = "graphics";
        string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + "_converted.png";
        string outputPath = Path.Combine(outputDir, outputFileName);

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        Document document;
        try
        {
            // Create a parser for the input file and parse the document.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter and convert the document to PNG format.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);

        // Inform the user of successful conversion.
        Console.WriteLine($"Converted PUB to PNG: {outputPath}");
    }
}