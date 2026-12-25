// Title: Convert PUB diagram to PNG image using Aspose.PUB
// Description: Demonstrates parsing a .pub file and converting it to a PNG image with Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB conversion category, showcasing how to use PubFactory to create a parser and a converter for transforming Publisher documents into image formats. Typical use cases include generating thumbnails, preview images, or exporting content for web display. Developers often work with IPubParser, IPubConverter, and PubExportFormats to automate document processing pipelines.
// Prompt: Convert diagram.pub to image.png. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Png; save each PNG output locally.
// Tags: conversion, png, aspose.pub, parser, converter, document-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to a PNG image using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Parses the input .pub file and converts it to PNG.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the input .pub file and the desired PNG output file.
        string inputPath = "diagram.pub";
        string outputPath = "image.png";

        try
        {
            // Create a parser for the .pub file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Create a converter and convert the Document to PNG format, saving the result.
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Png);
        }
        catch (IOException ex)
        {
            // Handle file‑related errors, such as missing input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}