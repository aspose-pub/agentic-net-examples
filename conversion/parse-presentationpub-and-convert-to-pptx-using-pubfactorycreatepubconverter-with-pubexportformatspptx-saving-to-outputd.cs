// Title: Convert PUB presentation to PPTX using Aspose.PUB
// Description: Demonstrates parsing a .pub file and converting it to a .pptx file with Aspose.PUB.
// Category-Description: This example belongs to the Aspose.PUB document conversion category, showcasing how to use PubFactory, IPubParser, and IPubConverter to transform Publisher files into PowerPoint presentations. Typical use cases include batch conversion of marketing materials or preparing slides for presentations. Developers often need to parse PUB files, handle I/O, and export to common office formats.
// Prompt: Parse presentation.pub and convert to PPTX using PubFactory.CreatePubConverter with PubExportFormats.Pptx, saving to OutputDir/presentation.pptx.
// Tags: conversion, pub, pptx, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

namespace PubToPptx
{
    /// <summary>
    /// Example program that converts a Publisher (.pub) file to PowerPoint (.pptx) using Aspose.PUB.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Parses the input .pub file and converts it to .pptx, saving the result in the specified output directory.
        /// </summary>
        static void Main(string[] args)
        {
            // Define input file and output directory paths
            string inputPath = "presentation.pub";
            string outputDir = "OutputDir";
            string outputPath = Path.Combine(outputDir, "presentation.pptx");

            Document document;
            try
            {
                // Create a parser for the .pub file and parse its contents
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing input file scenario
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // Create a converter and convert the parsed document to PPTX format
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Pptx);

            // Inform the user that conversion has completed
            Console.WriteLine($"Conversion completed: {outputPath}");
        }
    }
}