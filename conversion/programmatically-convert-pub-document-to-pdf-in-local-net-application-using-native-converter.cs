// Title: Convert Microsoft Publisher (.pub) to PDF using Aspose.Pub native converter
// Description: This example shows how to load a .pub file and programmatically convert it to a PDF document in a .NET application.
// Category-Description: Demonstrates Aspose.PUB library operations such as parsing Publisher files (IPubParser, Document) and converting them to PDF (IPdfConverter). Typical scenarios include batch document conversion, archiving, and preparing publications for distribution. Developers working with Aspose.PUB often need to automate format transformations using the native converter API.
// Prompt: Programmatically convert a PUB document to PDF in a local .NET application using the native converter.
// Tags: conversion, pub, pdf, aspose.pub, native-converter, document-conversion

using System;
using System.IO;
using Aspose.Pub;

namespace PubToPdfExample
{
    /// <summary>
    /// Entry point for the Pub to PDF conversion example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Loads a Publisher document and converts it to PDF using Aspose.Pub native converter.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define the input PUB file and the desired output PDF file.
            string inputPath = "example.pub";
            string outputPath = "example.pdf";

            Document document;
            try
            {
                // Create a parser for the input file and parse it into a Document object.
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

            // Create a PDF converter using the native Aspose.Pub converter.
            IPdfConverter converter = PubFactory.CreatePdfConverter();

            // Perform the conversion and write the PDF to the output path.
            converter.ConvertToPdf(document, outputPath);
            Console.WriteLine($"Conversion completed: {outputPath}");
        }
    }
}