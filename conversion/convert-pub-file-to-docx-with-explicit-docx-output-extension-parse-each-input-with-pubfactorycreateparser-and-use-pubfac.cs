// Title: Convert PUB to DOCX using Aspose.Pub
// Description: Demonstrates how to parse a Microsoft Publisher (.pub) file and convert it to a Word document (.docx) saved locally.
// Category-Description: This example is part of the Aspose.PUB file conversion collection, illustrating the use of PubFactory to create parsers and converters, parse PUB documents, and export them to DOCX via PubExportFormats. Typical scenarios include batch migration of Publisher content to editable Word format, preserving layout for downstream processing. Developers frequently need to automate such conversions, handle I/O errors, and integrate the output into document workflows.
// Prompt: Convert a PUB file to DOCX with an explicit .docx output extension. Parse each input with PubFactory.CreateParser and use PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Docx; save each DOCX output locally.
// Tags: conversion, pub, docx, aspose.pub, file-export, automation

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts a .pub file to .docx using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file and converts it to DOCX.
    /// </summary>
    static void Main()
    {
        // Define the input PUB file path and the desired DOCX output path.
        string inputPath = "input.pub";
        string outputPath = "output.docx";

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

        // Create a converter and export the parsed document to DOCX format.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);
    }
}