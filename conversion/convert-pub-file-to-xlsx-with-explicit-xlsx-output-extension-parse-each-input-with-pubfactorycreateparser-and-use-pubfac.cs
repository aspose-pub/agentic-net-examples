// Title: Convert PUB to XLSX with explicit .xlsx extension
// Description: Demonstrates how to parse a PUB file using Aspose.Pub and convert it to an Excel workbook saved as .xlsx.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform Publisher documents into spreadsheet formats. Typical scenarios include extracting tabular data from .pub files for analysis or reporting. Developers often need to programmatically convert multiple PUB files to XLSX in batch processes.
// Prompt: Convert a PUB file to XLSX with an explicit .xlsx output extension. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Xlsx; save each XLSX output locally.
// Tags: conversion, pub, xlsx, aspose.pub, parser, converter, export

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a single PUB file to an XLSX file using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Parses the input PUB file and converts it to XLSX.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.pub";
        string outputPath = "output.xlsx";

        Document document;
        try
        {
            // Create a parser for the input PUB file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object.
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
        // Convert the Document to XLSX format and save it to the specified output path.
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Xlsx);

        // Inform the user that conversion succeeded.
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}