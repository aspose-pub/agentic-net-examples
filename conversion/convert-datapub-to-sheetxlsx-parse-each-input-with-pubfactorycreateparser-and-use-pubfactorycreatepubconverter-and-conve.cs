// Title: Convert PUB document to XLSX spreadsheet
// Description: Demonstrates converting a .pub file to an .xlsx file using Aspose.PUB. The example parses the source PUB, converts it, and saves the result locally.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating how to use PubFactory to create parsers and converters for document transformations. Typical use cases include batch converting PUB files to Excel for data analysis or reporting. Developers often need to parse PUB content, convert to various formats like PDF, DOCX, or XLSX, and handle file I/O efficiently.
// Prompt: Convert data.pub to sheet.xlsx. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Xlsx; save each XLSX output locally.
// Tags: conversion, pub, xlsx, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to an .xlsx spreadsheet using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and converts it to XLSX format.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "data.pub";
        string outputPath = "sheet.xlsx";

        Document document;
        try
        {
            // Create a parser for the input PUB file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter instance
        IPubConverter converter = PubFactory.CreatePubConverter();
        // Convert the Document to XLSX format and save it
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Xlsx);
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}