// Title: Convert PUB file to BMP image using Aspose.Pub
// Description: This example parses a Microsoft Publisher (.pub) file and converts it to a BMP image, demonstrating basic file conversion with Aspose.Pub.
// Category-Description: Aspose.Pub conversion examples showcase how to work with Publisher documents using the PubFactory, IPubParser, Document, IPubConverter, and PubExportFormats classes. Typical scenarios include converting .pub files to images, PDFs, or other formats for reporting, archiving, or web display. Developers often need to parse a PUB file, ensure output directories exist, and export to the desired format.
// Prompt: Parse flyer.pub and convert to BMP using PubFactory.CreatePubConverter with PubExportFormats.Bmp, saving to OutputDir/flyer.bmp.
// Tags: conversion, bmp, pub, aspose.pub, parser, converter, export

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates parsing a .pub file and converting it to BMP using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs the conversion from flyer.pub to flyer.bmp.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "flyer.pub";
        string outputPath = Path.Combine("OutputDir", "flyer.bmp");

        try
        {
            // Create a parser for the input PUB file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Ensure the output directory exists before attempting to write the BMP file
            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Create a converter and export the Document to BMP format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Bmp);
        }
        catch (IOException ex)
        {
            // Handle missing input file or other I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}