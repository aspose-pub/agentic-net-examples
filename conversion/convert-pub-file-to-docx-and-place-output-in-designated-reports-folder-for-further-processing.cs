// Title: Convert PUB to DOCX and store in reports folder
// Description: Demonstrates how to parse a Microsoft Publisher (.pub) file and convert it to a DOCX document, saving the result in a designated reports directory for downstream processing.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, and IPubConverter to transform Publisher content into Office Open XML formats. Typical use cases include batch document conversion, automated report generation, and content migration workflows where developers need to programmatically handle PUB files.
// Prompt: Convert a PUB file to DOCX and place the output in a designated reports folder for further processing.
// Tags: conversion, docx, aspose.pub, ipubparser, ipubconverter, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the PUB to DOCX conversion example.
/// </summary>
class Program
{
    /// <summary>
    /// Parses the input PUB file, converts it to DOCX, and saves the result in the reports folder.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Path to the source PUB file
        string inputPath = "input.pub";

        // Folder where the converted DOCX will be placed
        string reportsFolder = "reports";

        // Full output path for the DOCX file
        string outputPath = Path.Combine(reportsFolder, "output.docx");

        // Ensure the reports folder exists (creates it if missing)
        Directory.CreateDirectory(reportsFolder);

        Document document;
        try
        {
            // Create a parser for the PUB file and parse its contents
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

        // Create a converter and convert the parsed document to DOCX format
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);

        // Inform the user that conversion succeeded
        Console.WriteLine($"Conversion completed. DOCX saved to: {outputPath}");
    }
}