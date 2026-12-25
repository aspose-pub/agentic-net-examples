// Title: Parse PUB file and export to CSV
// Description: Demonstrates how to read a .pub document using Aspose.Pub, convert it to CSV format, and save the result to a specified output directory.
// Category-Description: This example belongs to the Aspose.PUB conversion category, illustrating the use of PubFactory, IPubParser, and IPubConverter to transform Publisher documents into other formats such as CSV, PDF, or HTML. Developers often need to extract tabular data from .pub files for reporting or data analysis, and this snippet shows the typical workflow of parsing, handling errors, creating output folders, and invoking the converter.
// Prompt: Parse data.pub and convert to CSV using PubFactory.CreatePubConverter with PubExportFormats.Csv, saving to OutputDir/data.csv.
// Tags: parse, convert, csv, aspose.pub, pubfactory, ipubparser, ipubconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a .pub file and converts it to CSV using Aspose.Pub APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Parses the input PUB file, converts it to CSV, and writes the output.
    /// </summary>
    static void Main()
    {
        // Define input and output locations
        string inputPath = "data.pub";
        string outputDir = "OutputDir";
        string outputPath = Path.Combine(outputDir, "data.csv");

        Document document;

        // Parse the .pub file into a Document object
        try
        {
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

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Convert the parsed document to CSV format and save it
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Csv);
    }
}