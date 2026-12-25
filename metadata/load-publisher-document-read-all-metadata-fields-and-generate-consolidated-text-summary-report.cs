// Title: Extract Publisher Document Metadata and Generate Text Report
// Description: Loads a .pub file, reads its SummaryInfo and DocumentSummaryInfo metadata, and writes a consolidated text summary to a file.
// Category-Description: This example belongs to the Aspose.PUB metadata extraction category, demonstrating how to use the PubFactory, IPubParser, and Document classes to access document properties. Typical use cases include generating reports, auditing document information, and integrating metadata into content management workflows. Developers often need to retrieve these fields for compliance, search indexing, or migration tasks.
// Prompt: Load a Publisher document, read all metadata fields, and generate a consolidated text summary report.
// Tags: metadata extraction, text report, aspose.pub, publisher, document, summaryinfo, documentsummaryinfo

using System;
using System.IO;
using System.Text;
using Aspose.Pub;

/// <summary>
/// Demonstrates loading a Publisher document, extracting its metadata, and writing a text summary report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads a .pub file, extracts metadata, and saves a text report.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "sample.pub";
        string outputPath = "metadata_report.txt";

        Document document;
        try
        {
            // Create a parser for the Publisher file and parse it into a Document object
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

        // Use StringBuilder to assemble the metadata report
        var sb = new StringBuilder();

        // Extract and append SummaryInfo fields
        var summary = document.SummaryInfo;
        sb.AppendLine("=== SummaryInfo ===");
        sb.AppendLine($"Title: {summary.Title}");
        sb.AppendLine($"Subject: {summary.Subject}");
        sb.AppendLine($"Author: {summary.Author}");
        sb.AppendLine($"Keywords: {summary.Keywords}");
        sb.AppendLine($"Comments: {summary.Comments}");
        sb.AppendLine($"LastAuthor: {summary.LastAuthor}");
        sb.AppendLine($"Template: {summary.Template}");
        sb.AppendLine($"RevNumber: {summary.RevNumber}");
        sb.AppendLine($"AppName: {summary.AppName}");
        sb.AppendLine($"PageCount: {summary.PageCount}");
        sb.AppendLine($"WordCount: {summary.WordCount}");
        sb.AppendLine($"CharCount: {summary.CharCount}");
        sb.AppendLine($"DocSecurity: {summary.DocSecurity}");

        // Extract and append DocumentSummaryInfo fields
        var docSummary = document.DocumentSummaryInfo;
        sb.AppendLine();
        sb.AppendLine("=== DocumentSummaryInfo ===");
        sb.AppendLine($"Category: {docSummary.Category}");
        sb.AppendLine($"Company: {docSummary.Company}");
        sb.AppendLine($"Language: {docSummary.Language}");

        // Write the assembled report to the output file using UTF-8 encoding
        using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
        {
            writer.Write(sb.ToString());
        }

        // Inform the user that the report has been generated
        Console.WriteLine($"Metadata report generated: {outputPath}");
    }
}