// Title: Convert PUB to PDF (images excluded)
// Description: Demonstrates how to load a Microsoft Publisher (.pub) file and convert it to a PDF document using Aspose.Pub. Note that embedded images are not rendered in the resulting PDF.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, illustrating the use of PubFactory, IPubParser, and IPdfConverter to transform Publisher files into PDF format. Typical use cases include batch conversion of publications for archiving or distribution where image content is optional. Developers often need to handle missing files, configure converters, and output PDFs without embedded graphics.
// Prompt: Convert a PUB file to PDF while noting that embedded images are not included in the output.
// Tags: conversion, pdf, pub, aspose.pub, ipubparser, ipdfconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a Microsoft Publisher file to PDF using Aspose.Pub.
/// Embedded images are not included in the generated PDF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads the PUB file, performs conversion, and writes the PDF output.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "example.pub";
        string outputPath = "example.pdf";

        Document document;
        try
        {
            // Create a parser for the PUB file and parse it into a Document object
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

        // Create a PDF converter and convert the Document to a PDF file
        IPdfConverter pdfConverter = PubFactory.CreatePdfConverter();
        pdfConverter.ConvertToPdf(document, outputPath);

        // Inform the user that conversion has completed
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}