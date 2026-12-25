// Title: Convert PUB to PNG with explicit .png extension
// Description: Demonstrates how to parse a Microsoft Publisher (.pub) file and convert it to a PNG image using Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB file conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform Publisher documents into raster image formats. Typical use cases include generating preview images, thumbnails, or extracting visual content from PUB files for web display. Developers often need to parse the source document, select an export format, and save the result locally.
// Prompt: Convert a PUB file to PNG with an explicit .png output extension. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Png; save each PNG output locally.
// Tags: conversion, pub, png, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to a .png image using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and saves it as a PNG image.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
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
            // Handle the case where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter instance to perform the format conversion.
        IPubConverter converter = PubFactory.CreatePubConverter();

        // Convert the parsed document to PNG format and save it to the specified path.
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);
    }
}