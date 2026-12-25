// Title: Read Publisher document author metadata and generate a text report
// Description: Demonstrates loading a .pub file with Aspose.PUB, extracting the Author field from the document's summary information, and writing it to a simple text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use the PubFactory, IPubParser, and Document classes to access metadata. Typical use cases include extracting author, title, or other properties for reporting, indexing, or migration tasks. Developers working with Publisher files often need to read or modify such metadata programmatically.
// Prompt: Load a Publisher document, read the Author metadata, and write it to a text report.
// Tags: publisher, metadata, author, text report, aspose.pub, document parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that loads a Publisher (.pub) document, reads the Author metadata,
/// and writes the information to a plain‑text report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "document.pub";
        string outputPath = "author_report.txt";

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
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve the Author metadata; fall back to "Unknown" if not set.
        string author = document.SummaryInfo.Author ?? "Unknown";
        // Build the report content.
        string report = $"Author: {author}";

        // Write the report to the output text file.
        File.WriteAllText(outputPath, report);
    }
}