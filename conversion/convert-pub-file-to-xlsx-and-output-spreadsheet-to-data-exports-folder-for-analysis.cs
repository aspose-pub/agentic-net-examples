// Title: Convert PUB to XLSX and save to data_exports folder
// Description: Demonstrates how to parse a PUB file using Aspose.Pub and convert it to an XLSX spreadsheet saved in a designated output directory for further analysis.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, and IPubConverter to transform Publisher documents into spreadsheet formats. Typical use cases include extracting tabular data from PUB files for reporting, data mining, or integration with Excel-based workflows. Developers working with document automation often need to programmatically convert PUB files to XLSX for downstream processing.
// Prompt: Convert a PUB file to XLSX and output the spreadsheet to a data_exports folder for analysis.
// Tags: conversion, pub, xlsx, aspose.pub, data export

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Publisher (.pub) file to an Excel (.xlsx) file using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses the input PUB file and converts it to XLSX, saving the result in the data_exports folder.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the input PUB file and the output directory/filename
        string inputPath = "sample.pub";
        string outputDirectory = "data_exports";
        string outputPath = Path.Combine(outputDirectory, "sample.xlsx");

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        try
        {
            // Create a parser for the PUB file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Create a converter and convert the Document to XLSX format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Xlsx);

            // Inform the user that conversion succeeded
            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be found or accessed
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}