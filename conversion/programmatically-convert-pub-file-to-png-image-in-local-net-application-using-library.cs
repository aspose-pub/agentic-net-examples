// Title: Convert PUB document to PNG image using Aspose.PUB
// Description: Demonstrates how to load a .pub file and export it as a PNG image in a .NET console application.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory, IPubParser, and IPubConverter to transform Publisher files into raster image formats. Typical use cases include generating preview thumbnails, creating assets for web display, or batch processing publications. Developers often need to programmatically convert PUB files to common image formats like PNG or JPEG for further processing or integration.
// Prompt: Programmatically convert a PUB file to PNG image in a local .NET application using the library.
// Tags: conversion, pub, png, aspose.pub, document, image

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Publisher (.pub) file to a PNG image using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Loads the PUB file, converts it to PNG, and writes the output.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file and the desired PNG output file.
        string inputPath = "example.pub";
        string outputPath = "example.png";

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter instance capable of exporting to various formats.
        IPubConverter converter = PubFactory.CreatePubConverter();

        // Convert the parsed document to PNG format and save it to the output path.
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);

        // Inform the user that the conversion has completed successfully.
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}