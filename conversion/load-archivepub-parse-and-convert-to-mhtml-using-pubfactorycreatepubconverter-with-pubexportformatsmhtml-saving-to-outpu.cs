// Title: Convert PUB archive to MHTML using Aspose.PUB
// Description: Demonstrates loading a .pub file, parsing it with Aspose.PUB, and exporting the content as MHTML.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing how to use PubFactory, IPubParser, and IPubConverter to transform PUB archives into web‑friendly formats such as MHTML. Typical use cases include publishing legacy PUB documents to browsers or email clients. Developers often need to parse PUB files and export them to various formats using the PubExportFormats enumeration.
// Prompt: Load archive.pub, parse, and convert to MHTML using PubFactory.CreatePubConverter with PubExportFormats.Mhtml, saving to OutputDir/archive.mhtml.
// Tags: conversion, mhtml, pub, aspose.pub, parser, exporter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a PUB archive to MHTML using Aspose.PUB APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and exports it as MHTML to the specified output directory.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "archive.pub";
        string outputPath = Path.Combine("OutputDir", "archive.mhtml");

        // Ensure the output directory exists
        try
        {
            string? outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to create output directory: {ex.Message}");
            Environment.Exit(1);
        }

        Document document;
        // Parse the PUB file into a Document object
        try
        {
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Convert the Document to MHTML format and save it
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Mhtml);
    }
}