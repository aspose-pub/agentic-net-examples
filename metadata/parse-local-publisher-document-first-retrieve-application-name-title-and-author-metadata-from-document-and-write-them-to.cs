// Title: Extract Publisher document metadata and generate a text report
// Description: Demonstrates how to parse a local Microsoft Publisher (.pub) file using Aspose.PUB, retrieve key metadata (Application Name, Title, Author), and write the information to a plain‑text report file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating the use of PubFactory, IPubParser, and Document.SummaryInfo to access document properties. Typical use cases include automated metadata extraction, content inventory, or compliance reporting for Publisher files. Developers working with Publisher automation often need to read these properties without opening the file in the UI.
// Prompt: Parse a local Publisher document first. Retrieve Application Name, Title, and Author metadata from the Document and write them to a plain text report.
// Tags: publisher,metadata,aspose.pub,document parsing,text report

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates extracting metadata from a Publisher file and writing a report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the .pub file, reads metadata, and creates a text report.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output report paths
        string inputPath = "sample.pub";
        string reportPath = "report.txt";

        Document document;
        try
        {
            // Create a parser for the specified file and parse the document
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

        // Retrieve metadata values, using empty string as fallback for nulls
        string appName = document.SummaryInfo.AppName ?? string.Empty;
        string title = document.SummaryInfo.Title ?? string.Empty;
        string author = document.SummaryInfo.Author ?? string.Empty;

        // Build the report content with line breaks
        string reportContent = $"Application Name: {appName}{Environment.NewLine}" +
                               $"Title: {title}{Environment.NewLine}" +
                               $"Author: {author}{Environment.NewLine}";

        // Write the report to the specified file
        File.WriteAllText(reportPath, reportContent);
        Console.WriteLine($"Metadata report written to {reportPath}");
    }
}