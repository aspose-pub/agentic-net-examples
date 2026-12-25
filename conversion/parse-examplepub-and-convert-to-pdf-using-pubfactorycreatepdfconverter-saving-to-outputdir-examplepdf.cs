// Title: Convert PUB file to PDF using Aspose.Pub
// Description: Demonstrates parsing a .pub file and converting it to a PDF document with Aspose.Pub.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use PubFactory, IPubParser, and IPdfConverter to transform Publisher files into PDF format. Typical use cases include batch conversion of .pub files for archiving, sharing, or printing. Developers working with publishing workflows often need to programmatically convert PUB documents to universally readable PDFs.
// Prompt: Parse example.pub and convert to PDF using PubFactory.CreatePdfConverter, saving to OutputDir/example.pdf.
// Tags: conversion, pdf, pub, aspose.pub, parser, pdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the PUB to PDF conversion example.
/// </summary>
class Program
{
    /// <summary>
    /// Parses a .pub file and converts it to PDF, saving the result to the specified output directory.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "example.pub";
        string outputPath = Path.Combine("OutputDir", "example.pdf");

        try
        {
            // Create a parser for the .pub file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Ensure the output directory exists
            string outDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            // Create a PDF converter and perform the conversion
            IPdfConverter converter = PubFactory.CreatePdfConverter();
            converter.ConvertToPdf(document, outputPath);

            // Inform the user of successful conversion
            Console.WriteLine($"Conversion successful: {outputPath}");
        }
        catch (IOException ex)
        {
            // Handle missing input file or other I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}