// Title: Convert PUB file to HTML and store in web_content directory
// Description: This example shows how to use Aspose.Pub to parse a .pub document, convert it to HTML, and write the output to a designated publishing folder.
// Category-Description: Aspose.PUB conversion examples demonstrate how to work with Microsoft Publisher files in .NET. They cover parsing PUB files (IPubParser), converting documents to various formats (IPubConverter, PubExportFormats), and handling file I/O. Typical scenarios include preparing content for web publishing, archiving, or further processing. Developers often need to automate batch conversions or integrate Publisher content into web applications.
// Prompt: Convert a PUB file to HTML and write the resulting file to a web_content directory for publishing.
// Tags: conversion, pub, html, aspose.pub, file-output, publishing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates converting a Microsoft Publisher (.pub) file to HTML using Aspose.Pub and saving the result to a web_content folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs parsing, conversion, and writes the HTML file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input PUB file and output locations
        string inputPath = "sample.pub";
        string outputDirectory = "web_content";
        string outputPath = Path.Combine(outputDirectory, "sample.html");

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        try
        {
            // Create a parser for the input PUB file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the PUB file into a Document object
            Document document = parser.Parse();

            // Create a converter capable of exporting to various formats
            IPubConverter converter = PubFactory.CreatePubConverter();
            // Convert the Document to HTML and write to the output path
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);
        }
        catch (IOException ex)
        {
            // Handle missing input file or other I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}