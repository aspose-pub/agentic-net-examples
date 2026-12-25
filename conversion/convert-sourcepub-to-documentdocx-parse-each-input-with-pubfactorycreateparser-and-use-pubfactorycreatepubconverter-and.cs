// Title: Convert a PUB file to DOCX using Aspose.Pub
// Description: Demonstrates how to parse a .pub file and convert it to a .docx document with Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB conversion category, showing how to use PubFactory to create parsers and converters, parse PUB content into a Document object, and export it to common office formats such as DOCX. Developers working with legacy Publisher files often need to programmatically transform them for modern workflows, and this snippet illustrates the typical API usage pattern.
// Prompt: Convert source.pub to document.docx. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Docx; save each DOCX output locally.
// Tags: conversion, pub, docx, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to .docx using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the source PUB file and converts it to DOCX format.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "source.pub";
        string outputPath = "document.docx";

        Document document;
        try
        {
            // Create a parser for the input PUB file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing input file errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter instance for format conversion
        IPubConverter converter = PubFactory.CreatePubConverter();

        // Convert the parsed Document to DOCX and save it locally
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}