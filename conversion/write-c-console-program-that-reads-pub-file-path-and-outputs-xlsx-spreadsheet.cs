// Title: Convert PUB file to XLSX spreadsheet using Aspose.PUB
// Description: Demonstrates how to read a Microsoft Publisher (.pub) file and export its contents to an Excel (.xlsx) workbook.
// Category-Description: This example belongs to the Aspose.PUB conversion category, showcasing the use of IPubParser, Document, and IPubConverter classes to transform Publisher documents into other formats. Typical use cases include batch conversion of marketing materials to spreadsheets for data analysis. Developers often need quick, programmatic ways to extract layout or content from PUB files into editable formats like XLSX.
// Prompt: Write a C# console program that reads a PUB file path and outputs an XLSX spreadsheet.
// Tags: conversion, pub, xlsx, aspose.pub, console

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Publisher file to an Excel workbook using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and converts it to XLSX.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file path and the desired output XLSX file path.
        string inputPath = "input.pub";
        string outputPath = "output.xlsx";

        try
        {
            // Create a parser for the specified PUB file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object.
            Document document = parser.Parse();

            // Create a converter capable of exporting to various formats.
            IPubConverter converter = PubFactory.CreatePubConverter();
            // Convert the Document to XLSX format and save it to the output path.
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Xlsx);

            // Inform the user that the conversion succeeded.
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}