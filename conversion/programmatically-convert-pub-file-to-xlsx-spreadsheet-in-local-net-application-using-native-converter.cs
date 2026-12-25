// Title: Convert PUB file to XLSX spreadsheet using Aspose.Pub native converter
// Description: This example shows how to load a Microsoft Publisher (.pub) document and convert it to an Excel (.xlsx) file in a .NET application.
// Category-Description: Demonstrates Aspose.PUB conversion operations, covering parsing of PUB files with IPubParser, creating Document objects, and using IPubConverter to export to various formats such as XLSX. Typical scenarios include extracting tabular data from Publisher publications for analysis or reporting. Developers working with document automation often need to transform Publisher content into spreadsheet-friendly formats, and this example illustrates the essential API usage.
// Prompt: Programmatically convert a PUB file to XLSX spreadsheet in a local .NET application using the native converter.
// Tags: conversion, xlsx, aspose.pub, ipubparser, ipubconverter, pubexportformats

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Microsoft Publisher file to an Excel spreadsheet using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses the input PUB file and converts it to XLSX.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "example.pub";
        string outputPath = "example.xlsx";

        // Variable to hold the parsed document
        Document document;
        try
        {
            // Create a parser for the input PUB file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object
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
        // Convert the Document to XLSX format and save to outputPath
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Xlsx);
        // Inform the user that conversion succeeded
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}