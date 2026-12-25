// Title: Convert PUB files to XLSX in a batch
// Description: Demonstrates how to convert each PUB file in a folder to an individual XLSX file using Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats for batch processing. Developers often need to extract data from multiple PUB documents and export them to spreadsheet formats like XLSX for reporting or further analysis. The pattern shown here is common for automating large‑scale document transformations in .NET applications.
// Prompt: Convert all PUB files in a directory to separate XLSX files using a local .NET loop. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Xlsx; save each XLSX output locally.
// Tags: conversion, pub, xlsx, batch, aspose.pub, ipubparser, ipubconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Batch converts all PUB files in a specified input folder to individual XLSX files
/// using Aspose.Pub's parser and converter APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Scans the input directory for *.pub files,
    /// converts each to XLSX, and writes the results to the output directory.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define source and destination folders.
        string inputDirectory = "InputPubFiles";
        string outputDirectory = "OutputXlsxFiles";

        // Retrieve all PUB files from the input folder.
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputDirectory, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input directory not found or inaccessible: {inputDirectory} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputDirectory);

        // Process each PUB file individually.
        foreach (string inputPath in pubFiles)
        {
            // Build the output XLSX file path based on the input file name.
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".xlsx");

            try
            {
                // Parse the PUB document.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document document = parser.Parse();

                // Convert the parsed document to XLSX format.
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Xlsx);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error processing file: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}