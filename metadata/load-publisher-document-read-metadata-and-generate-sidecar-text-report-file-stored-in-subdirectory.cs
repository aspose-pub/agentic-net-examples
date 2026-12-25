// Title: Generate Publisher Metadata Report as Sidecar Text File
// Description: Loads a .pub file, extracts its metadata, and writes a formatted text report to a subdirectory.
// Category-Description: This example demonstrates basic Aspose.PUB operations for reading Publisher documents. It uses the PubFactory, IPubParser, and Document classes to parse a .pub file and access its SummaryInfo and DocumentSummaryInfo properties. Typical use cases include extracting document metadata, creating sidecar files for indexing, or generating audit reports. Developers working with Publisher files often need to programmatically retrieve metadata for compliance, search integration, or content management workflows.
// Prompt: Load a Publisher document, read metadata, and generate a sidecar text report file stored in a subdirectory.
// Tags: metadata, sidecar, text report, aspose.pub, document parsing, file i/o

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates how to load a Publisher document, read its metadata, and generate a sidecar text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses the .pub file, extracts metadata, and writes a report.
    /// </summary>
    static void Main()
    {
        // Define input file and report output locations
        string inputPath = "document.pub";
        string reportDirectory = "Report";
        string reportPath = Path.Combine(reportDirectory, "metadata_report.txt");

        Document document;
        try
        {
            // Create a parser for the input Publisher file and parse it into a Document object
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

        // Ensure the target directory for the report exists
        Directory.CreateDirectory(reportDirectory);

        // Write metadata to the sidecar text file
        using (StreamWriter writer = new StreamWriter(reportPath))
        {
            writer.WriteLine("Publisher Document Metadata Report");
            writer.WriteLine($"Source File: {inputPath}");
            writer.WriteLine();

            // Write SummaryInfo section
            writer.WriteLine("[SummaryInfo]");
            writer.WriteLine($"Title: {document.SummaryInfo.Title ?? "N/A"}");
            writer.WriteLine($"Subject: {document.SummaryInfo.Subject ?? "N/A"}");
            writer.WriteLine($"Author: {document.SummaryInfo.Author ?? "N/A"}");
            writer.WriteLine($"Keywords: {document.SummaryInfo.Keywords ?? "N/A"}");
            writer.WriteLine($"Comments: {document.SummaryInfo.Comments ?? "N/A"}");
            writer.WriteLine($"LastAuthor: {document.SummaryInfo.LastAuthor ?? "N/A"}");
            writer.WriteLine($"Template: {document.SummaryInfo.Template ?? "N/A"}");
            writer.WriteLine($"RevNumber: {document.SummaryInfo.RevNumber ?? "N/A"}");
            writer.WriteLine($"AppName: {document.SummaryInfo.AppName ?? "N/A"}");
            writer.WriteLine($"PageCount: {document.SummaryInfo.PageCount}");
            writer.WriteLine($"WordCount: {document.SummaryInfo.WordCount}");
            writer.WriteLine($"CharCount: {document.SummaryInfo.CharCount}");
            writer.WriteLine($"DocSecurity: {document.SummaryInfo.DocSecurity}");
            writer.WriteLine();

            // Write DocumentSummaryInfo section
            writer.WriteLine("[DocSummaryInfo]");
            writer.WriteLine($"Category: {document.DocumentSummaryInfo.Category ?? "N/A"}");
            writer.WriteLine($"Company: {document.DocumentSummaryInfo.Company ?? "N/A"}");
            writer.WriteLine($"Language: {document.DocumentSummaryInfo.Language ?? "N/A"}");
        }

        // Inform the user where the report was generated
        Console.WriteLine($"Metadata report generated at: {reportPath}");
    }
}