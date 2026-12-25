// Title: Convert PUB spreadsheet to XLS using Aspose.Pub
// Description: This example loads a .pub spreadsheet file, parses it with Aspose.Pub, and converts it to Excel 2003 XML format (XLS) saved in an output directory.
// Category-Description: Aspose.PUB conversion examples demonstrate how to work with PUB documents using the PubFactory, IPubParser, IPubConverter, and PubExportFormats classes. Typical scenarios include converting PUB files to PDF, XLS, DOCX, or image formats for reporting, data exchange, or archival. Developers often need to parse a PUB document, choose an export format, and save the result to a specific location.
// Prompt: Load spreadsheet.pub, parse, and convert to XLS using PubFactory.CreatePubConverter with PubExportFormats.Xls, saving to OutputDir/spreadsheet.xls. PubExportFormats.Xls writes Excel 2003 XML serialization, not a binary workbook.
// Tags: conversion, pub, xls, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a PUB spreadsheet to XLS format using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses the input PUB file and converts it to XLS.
    /// </summary>
    static void Main()
    {
        // Input PUB file path
        string inputPath = "spreadsheet.pub";

        // Output XLS file path inside the OutputDir folder
        string outputPath = Path.Combine("OutputDir", "spreadsheet.xls");

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter and convert the Document to XLS format
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Xls);

        // Inform the user that conversion succeeded
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}