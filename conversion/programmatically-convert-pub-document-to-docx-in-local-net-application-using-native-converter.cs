// Title: Convert PUB to DOCX using Aspose.PUB native converter
// Description: Demonstrates how to programmatically convert a Microsoft Publisher (.pub) file to a Word document (.docx) in a .NET console application.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing the use of core API classes such as PubFactory, IPubParser, Document, IPubConverter, and PubExportFormats. Typical scenarios include batch conversion of Publisher files to editable formats, integration into document workflows, and automated content migration. Developers working with publishing formats often need reliable, code‑based conversion utilities, and this snippet illustrates a straightforward approach using the native converter.
// Prompt: Programmatically convert a PUB document to DOCX in a local .NET application using the native converter.
// Tags: conversion, pub, docx, aspose.pub, native-converter, .net

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to .docx using Aspose.PUB's native converter.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs parsing of the input PUB file and converts it to DOCX.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file path and the desired output DOCX file path.
        string inputPath = "example.pub";
        string outputPath = "example.docx";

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

        // Create a converter instance and convert the parsed document to DOCX format.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);

        // Inform the user that conversion has completed successfully.
        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}