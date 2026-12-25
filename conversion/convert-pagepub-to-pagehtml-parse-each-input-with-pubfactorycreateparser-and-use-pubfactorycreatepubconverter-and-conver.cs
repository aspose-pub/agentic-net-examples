// Title: Convert PUB document to HTML using Aspose.PUB
// Description: Demonstrates how to parse a .pub file and convert it to an HTML file with Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory to create parsers and converters, and PubExportFormats for output. Typical use cases include batch converting Publisher files to web‑friendly formats. Developers often need to read .pub files, transform them, and save the results programmatically.
// Prompt: Convert page.pub to page.html. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Html; save each HTML output locally.
// Tags: conversion, html, pub, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to HTML using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and writes the HTML output.
    /// </summary>
    static void Main()
    {
        // Define the source PUB file and the target HTML file.
        string inputPath = "page.pub";
        string outputPath = "page.html";

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object.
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

        // Create a converter instance.
        IPubConverter converter = PubFactory.CreatePubConverter();

        // Convert the parsed document to HTML and save it to the output path.
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);
    }
}