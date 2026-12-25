// Title: Convert PUB files to DOCX in a .NET console app
// Description: Demonstrates how to locate all .pub files in a given folder, parse each with Aspose.Pub, and export them as .docx documents.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform Publisher documents to Microsoft Word format. Typical scenarios include batch processing of publishing assets for editing, archiving, or downstream workflows. Developers often need to automate bulk conversions, and this snippet shows the essential steps.
// Prompt: In a local .NET console application, accept a source folder argument and convert every contained PUB file to a separate DOCX file. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Docx; save each DOCX output locally.
// Tags: conversion, docx, pub, aspose.pub, batch-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Console application that batch‑converts all PUB files in a specified folder to DOCX format
/// using Aspose.Pub's parsing and conversion APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans a hard‑coded source folder for *.pub files, converts each to DOCX,
    /// and writes the output beside the source file.
    /// </summary>
    static void Main()
    {
        // Define the folder that contains the source .pub files.
        string sourceFolder = "PubFiles";

        // Verify that the source folder exists; abort if it does not.
        if (!Directory.Exists(sourceFolder))
        {
            Console.WriteLine($"Source folder not found: {sourceFolder}");
            Environment.Exit(1);
        }

        // Retrieve all PUB files in the folder.
        string[] pubFiles = Directory.GetFiles(sourceFolder, "*.pub");

        // Process each PUB file individually.
        foreach (string pubPath in pubFiles)
        {
            // Build the output DOCX file path using the same name as the source file.
            string outputPath = Path.Combine(
                sourceFolder,
                Path.GetFileNameWithoutExtension(pubPath) + ".docx");

            try
            {
                // Create a parser for the current PUB file and parse it into a Document object.
                IPubParser parser = PubFactory.CreateParser(pubPath);
                Document document = parser.Parse();

                // Create a converter and export the Document to DOCX format.
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);
            }
            catch (IOException ex)
            {
                // Report any I/O errors and terminate the program.
                Console.WriteLine($"Error processing file '{pubPath}': {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}