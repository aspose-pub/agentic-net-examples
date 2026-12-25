// Title: Convert PUB document to PDF using Aspose.PUB
// Description: Demonstrates how to parse a .pub file and convert it to a PDF file with Aspose.PUB library.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing the use of PubFactory to create a parser (IPubParser) and a PDF converter (IPdfConverter). Typical use cases include batch conversion of Publisher files to PDF for archiving or distribution. Developers often need to load a .pub file, parse its content, and generate a PDF output using these core API classes.
// Prompt: Convert input.pub to output.pdf. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePdfConverter and ConvertToPdf; save each PDF output locally.
// Tags: conversion, pub, pdf, aspose.pub, parser, pdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to a PDF using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input .pub file and writes the resulting PDF to disk.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "input.pub";
        string outputPath = "output.pdf";

        Document document;
        try
        {
            // Create a parser for the .pub file and parse its contents into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a PDF converter and convert the parsed Document to a PDF file.
        IPdfConverter converter = PubFactory.CreatePdfConverter();
        converter.ConvertToPdf(document, outputPath);

        // Inform the user that conversion succeeded.
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}