// Title: Batch convert PUB files to CSV using Aspose.Pub
// Description: This example converts every .pub document in a source folder to CSV format, demonstrating the use of Aspose.Pub's conversion API for bulk processing.
// Category-Description: Aspose.PUB batch processing examples showcase how to work with the PubFactory, IPubParser, IPubConverter, and PubExportFormats classes to transform PUB documents into various output formats such as CSV, PDF, or HTML. Typical scenarios include data extraction, migration, and reporting where developers need to automate conversion of multiple PUB files efficiently.
// Prompt: Batch convert all PUB files in DataSet to CSV using PubFactory.CreatePubConverter with PubExportFormats.Csv, writing outputs to CsvFolder.
// Tags: batch conversion, csv, pub, aspose.pub, ipubconverter, ipubparser, export, file conversion

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates batch conversion of PUB files to CSV using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans the input folder for .pub files, parses each document, and writes a CSV file to the output folder.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output directories
        string inputFolder = "DataSet";
        string outputFolder = "CsvFolder";

        // Ensure the output directory exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Retrieve all .pub files from the input folder
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputFolder, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error accessing input folder: {inputFolder} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter instance using the factory
        IPubConverter converter = PubFactory.CreatePubConverter();

        // Process each PUB file
        foreach (string inputPath in pubFiles)
        {
            Document document;
            try
            {
                // Parse the PUB file into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Build the output CSV file path
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".csv");

            // Convert the document to CSV format
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Csv);
        }
    }
}