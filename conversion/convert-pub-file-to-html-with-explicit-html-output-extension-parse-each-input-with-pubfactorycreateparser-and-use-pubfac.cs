// Title: Convert PUB to HTML with explicit .html extension
// Description: Demonstrates how to parse a Microsoft Publisher (.pub) file and convert it to an HTML file using Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB file conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform Publisher documents into web-friendly HTML. Typical use cases include publishing content online, extracting text and images, or integrating Publisher files into web applications. Developers often need to automate batch conversions or integrate conversion logic into services.
// Prompt: Convert a PUB file to HTML with an explicit .html output extension. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Html; save each HTML output locally.
// Tags: conversion, html, pub, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to .html using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and writes the HTML output.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "sample.pub";
        string outputPath = "sample.html";

        try
        {
            // Create a parser for the input PUB file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the document into an Aspose.Pub Document object
            Document document = parser.Parse();

            // Create a converter instance
            IPubConverter converter = PubFactory.CreatePubConverter();
            // Convert the document to HTML and save to the specified output path
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);
        }
        catch (IOException ex)
        {
            // Handle missing input file or I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}