// Title: Convert PUB files to DOCX in a folder
// Description: Demonstrates converting each PUB file in a specified input directory to a DOCX file using Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB batch conversion category, showcasing how to use PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform multiple PUB documents to DOCX. Typical use cases include automated document migration, archival processing, and content repurposing where developers need to convert large sets of PUB files programmatically.
// Prompt: Convert all PUB files in a folder to separate DOCX files using a local .NET loop. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Docx; save each DOCX output locally.
// Tags: conversion, pub, docx, batch, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Provides a console application that batch‑converts PUB files to DOCX format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Scans an input folder for *.pub files,
    /// converts each to DOCX using Aspose.Pub, and writes the results to an output folder.
    /// </summary>
    static void Main()
    {
        // Define source and destination directories
        string inputFolder = "InputPubFiles";
        string outputFolder = "OutputDocxFiles";

        // Ensure the output directory exists (creates it if missing)
        Directory.CreateDirectory(outputFolder);

        // Verify the input folder exists; abort if it does not
        if (!Directory.Exists(inputFolder))
        {
            Console.WriteLine($"Input folder not found: {inputFolder}");
            Environment.Exit(1);
        }

        // Retrieve all PUB files from the input directory
        string[] pubFiles = Directory.GetFiles(inputFolder, "*.pub");

        // Process each PUB file individually
        foreach (string pubPath in pubFiles)
        {
            // Build the output DOCX file path using the same base name
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(pubPath);
            string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".docx");

            try
            {
                // Parse the PUB file into an Aspose.Pub Document object
                IPubParser parser = PubFactory.CreateParser(pubPath);
                Document document = parser.Parse();

                // Convert the Document to DOCX format and save it
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);
            }
            catch (IOException ex)
            {
                // Report any I/O errors and terminate the program
                Console.WriteLine($"Error processing file '{pubPath}': {ex.Message}");
                Environment.Exit(1);
            }
        }

        // Inform the user that the batch conversion has completed
        Console.WriteLine("All PUB files have been converted to DOCX.");
    }
}