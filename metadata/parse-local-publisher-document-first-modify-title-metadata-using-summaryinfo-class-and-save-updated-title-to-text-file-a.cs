// Title: Modify Publisher document title metadata and export to text file
// Description: Demonstrates how to parse a local Publisher (.pub) file, change its Title metadata using SummaryInfo, and write the updated title to a text file.
// Category-Description: This example belongs to the Aspose.PUB document manipulation category, showcasing core API classes such as PubFactory, IPubParser, Document, and SummaryInfo. Typical use cases include reading, editing, and extracting metadata from Publisher publications without altering the original file content. Developers often need to programmatically update metadata for reporting, indexing, or content management workflows.
// Prompt: Parse a local Publisher document first. Modify the Title metadata using the SummaryInfo class and save the updated title to a text file. Apply documented SummaryInfo setters in memory only; persist the report, not an edited publication.
// Tags: publisher, metadata, summaryinfo, aspose.pub, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a Publisher document, updates its Title metadata,
/// and writes the new title to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output text file paths.
        string inputPath = "example.pub";
        string outputPath = "title.txt";

        Document document;

        // Attempt to parse the Publisher document.
        try
        {
            // Create a parser for the specified file.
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

        // Create a new SummaryInfo instance and set the Title metadata.
        var newInfo = new SummaryInfo();
        newInfo.SetTitle("New Title");

        // Apply the updated SummaryInfo to the document (in-memory only).
        document.SetSummaryInfo(newInfo);

        // Retrieve the updated title from the document's SummaryInfo.
        string updatedTitle = document.SummaryInfo.Title;

        // Write the updated title to the output text file.
        File.WriteAllText(outputPath, updatedTitle);
    }
}