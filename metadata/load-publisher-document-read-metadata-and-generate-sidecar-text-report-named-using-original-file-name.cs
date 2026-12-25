// Title: Generate Publisher Metadata Sidecar Report
// Description: Demonstrates loading a Microsoft Publisher (.pub) file, reading its built‑in metadata, and creating a plain‑text sidecar report whose filename is derived from the original document.
// Category-Description: This example belongs to the Aspose.PUB metadata extraction category. It showcases the PubFactory, IPubParser, Document, SummaryInfo, and DocumentSummaryInfo classes, which developers commonly use to read document properties, generate reports, or migrate metadata to other systems. Typical scenarios include automated document audits, content indexing, and compliance checks.
// Prompt: Load a Publisher document, read metadata, and generate a sidecar text report named using the original file name.
// Tags: publisher, metadata, sidecar, text, aspose.pub, document, report

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that extracts metadata from a Publisher document and writes it to a sidecar text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the .pub file, reads its summary information, and creates a metadata report.
    /// </summary>
    static void Main()
    {
        // Path to the source Publisher file
        string inputPath = "example.pub";

        // Build the report file path using the original file name with a "_metadata.txt" suffix
        string reportPath = Path.Combine(
            Path.GetDirectoryName(inputPath) ?? string.Empty,
            Path.GetFileNameWithoutExtension(inputPath) + "_metadata.txt");

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object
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

        // Retrieve built‑in summary and document‑summary information
        var summary = document.SummaryInfo;
        var docSummary = document.DocumentSummaryInfo;

        // Assemble the metadata report as a multi‑line string
        var report = $"Title: {summary.Title}{Environment.NewLine}" +
                     $"Subject: {summary.Subject}{Environment.NewLine}" +
                     $"Author: {summary.Author}{Environment.NewLine}" +
                     $"Keywords: {summary.Keywords}{Environment.NewLine}" +
                     $"Comments: {summary.Comments}{Environment.NewLine}" +
                     $"Last Author: {summary.LastAuthor}{Environment.NewLine}" +
                     $"Template: {summary.Template}{Environment.NewLine}" +
                     $"Revision Number: {summary.RevNumber}{Environment.NewLine}" +
                     $"Application Name: {summary.AppName}{Environment.NewLine}" +
                     $"Page Count: {summary.PageCount}{Environment.NewLine}" +
                     $"Word Count: {summary.WordCount}{Environment.NewLine}" +
                     $"Character Count: {summary.CharCount}{Environment.NewLine}" +
                     $"Document Security: {summary.DocSecurity}{Environment.NewLine}" +
                     $"Category: {docSummary.Category}{Environment.NewLine}" +
                     $"Company: {docSummary.Company}{Environment.NewLine}" +
                     $"Language: {docSummary.Language}{Environment.NewLine}";

        // Write the report to the sidecar text file
        File.WriteAllText(reportPath, report);

        // Inform the user that the report was generated
        Console.WriteLine($"Metadata report generated: {reportPath}");
    }
}