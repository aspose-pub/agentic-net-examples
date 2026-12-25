// Title: Convert PUB files to HTML using Aspose.PUB
// Description: Demonstrates batch conversion of PUB documents in a folder to separate HTML files, illustrating how to parse and export using Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats for converting PUB files to other formats. Typical scenarios include batch publishing, content migration, and archiving where developers need to programmatically transform PUB documents to web‑friendly HTML. The snippet serves as a reference for developers implementing automated conversion pipelines.
// Prompt: Convert all PUB files in a folder to separate HTML outputs using a local .NET loop. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Html; save each HTML output locally.
// Tags: conversion, html, pubfactory, ipubparser, ipubconverter, aspnet, batch-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates batch conversion of PUB files to HTML using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans a source folder for *.pub files, converts each to HTML, and writes the results to an output folder.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output directories
        string inputFolder = "PubFiles";
        string outputFolder = "HtmlOutputs";

        // Ensure the output directory exists (creates if missing)
        Directory.CreateDirectory(outputFolder);

        // Retrieve all PUB files from the input folder
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputFolder, "*.pub");
        }
        catch (IOException ex)
        {
            // Report missing input folder and terminate
            Console.WriteLine($"Input folder not found: {inputFolder} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually
        foreach (string pubPath in pubFiles)
        {
            // Build the output HTML file path based on the source file name
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(pubPath);
            string htmlPath = Path.Combine(outputFolder, fileNameWithoutExt + ".html");

            try
            {
                // Parse the PUB document
                IPubParser parser = PubFactory.CreateParser(pubPath);
                Document document = parser.Parse();

                // Convert the parsed document to HTML
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, htmlPath, PubExportFormats.Html);

                // Log successful conversion
                Console.WriteLine($"Converted: {pubPath} -> {htmlPath}");
            }
            catch (IOException ex)
            {
                // Report file‑specific errors and abort the process
                Console.WriteLine($"Input file not found: {pubPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}