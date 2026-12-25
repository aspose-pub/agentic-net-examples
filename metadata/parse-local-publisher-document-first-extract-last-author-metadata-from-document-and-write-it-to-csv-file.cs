// Title: Extract Last Author metadata from a Publisher document and export to CSV
// Description: Demonstrates how to parse a local Microsoft Publisher (.pub) file using Aspose.PUB, retrieve the Last Author metadata, and write it to a CSV file.
// Category-Description: This example belongs to the Aspose.PUB document metadata extraction category. It showcases the use of PubFactory, IPubParser, and Document.SummaryInfo to access common metadata properties. Developers working with Publisher files often need to read or export metadata such as author, title, or creation date for reporting or migration tasks.
// Prompt: Parse a local Publisher document first. Extract the Last Author metadata from a Document and write it to a CSV file.
// Tags: pub, metadata, csv, aspose.pub, document parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Parses a Publisher file, extracts the Last Author metadata, and writes it to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Handles file parsing, metadata extraction, and CSV output.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output CSV file paths.
        string inputPath = "sample.pub";
        string outputPath = "metadata.csv";

        Document document;
        try
        {
            // Create a parser for the specified Publisher file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object.
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Report missing or inaccessible input file and terminate the program.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve the Last Author metadata; use empty string if not present.
        string lastAuthor = document.SummaryInfo.LastAuthor ?? string.Empty;

        // Write the metadata to a CSV file with a header row.
        using (var writer = new StreamWriter(outputPath))
        {
            writer.WriteLine("LastAuthor");
            writer.WriteLine(lastAuthor);
        }
    }
}