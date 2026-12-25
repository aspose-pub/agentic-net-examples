// Title: Generate Publisher Metadata Report
// Description: Loads a Microsoft Publisher (.pub) file, extracts its summary and document summary information, and writes a text side‑car report containing title, author, page, word, and character counts.
// Category-Description: This example demonstrates basic Aspose.PUB metadata extraction, a common task when processing Publisher documents for indexing, migration, or reporting. It utilizes the PubFactory, IPubParser, Document, SummaryInfo, and DocSummaryInfo classes to read document properties. Developers often need to generate side‑car files or integrate metadata into content management workflows.
// Prompt: Load a Publisher document, read metadata and counts, and generate a sidecar text report including character, word, page counts.
// Tags: metadata,report,sidecar,text,aspose.pub,document,summaryinfo,docsummaryinfo

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates how to load a Publisher document, read its metadata, and generate a side‑car text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses a .pub file, extracts summary information, and writes a report.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output report paths.
        string inputPath = "sample.pub";
        string reportPath = "metadata_report.txt";

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve summary and document summary information from the parsed document.
        SummaryInfo si = document.SummaryInfo;
        DocSummaryInfo dsi = document.DocumentSummaryInfo;

        // Build a multi‑line report string containing selected metadata fields.
        string report =
            $"Title: {si.Title}{Environment.NewLine}" +
            $"Subject: {si.Subject}{Environment.NewLine}" +
            $"Author: {si.Author}{Environment.NewLine}" +
            $"Keywords: {si.Keywords}{Environment.NewLine}" +
            $"Comments: {si.Comments}{Environment.NewLine}" +
            $"Last Author: {si.LastAuthor}{Environment.NewLine}" +
            $"Template: {si.Template}{Environment.NewLine}" +
            $"Revision Number: {si.RevNumber}{Environment.NewLine}" +
            $"Application Name: {si.AppName}{Environment.NewLine}" +
            $"Page Count: {si.PageCount}{Environment.NewLine}" +
            $"Word Count: {si.WordCount}{Environment.NewLine}" +
            $"Character Count: {si.CharCount}{Environment.NewLine}" +
            $"Document Security: {si.DocSecurity}{Environment.NewLine}" +
            $"Category: {dsi.Category}{Environment.NewLine}" +
            $"Company: {dsi.Company}{Environment.NewLine}" +
            $"Language: {dsi.Language}{Environment.NewLine}";

        // Write the report to the specified file using a StreamWriter.
        using (StreamWriter writer = new StreamWriter(reportPath))
        {
            writer.Write(report);
        }

        // Inform the user that the report has been generated.
        Console.WriteLine($"Metadata report generated at: {reportPath}");
    }
}