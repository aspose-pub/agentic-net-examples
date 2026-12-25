// Title: Generate Publisher Metadata Report with Timestamped Filename
// Description: Loads a .pub file using Aspose.PUB, extracts its summary and document summary information, and writes the metadata to a timestamped text report.
// Category-Description: Demonstrates basic Aspose.PUB document processing – creating a parser via PubFactory, accessing Document.SummaryInfo and Document.DocumentSummaryInfo, and exporting data to a side‑car text file. Useful for developers who need to audit or log Publisher document properties in batch workflows.
// Prompt: Load a Publisher document, read metadata, and generate a sidecar text report file with timestamp in its name.
// Tags: publisher,metadata,report,text,aspose.pub,document,summaryinfo

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that reads metadata from a Publisher document and creates a timestamped text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input Publisher file path.
        string inputPath = "example.pub";

        // Generate a timestamp string for the report filename.
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string reportPath = $"report_{timestamp}.txt";

        Document document;
        try
        {
            // Create a parser for the input file and parse the document.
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

        // Retrieve summary and document summary information.
        var summary = document.SummaryInfo;
        var docSummary = document.DocumentSummaryInfo;

        // Prepare lines containing metadata values.
        string[] lines = new[]
        {
            $"Title: {summary.Title}",
            $"Subject: {summary.Subject}",
            $"Author: {summary.Author}",
            $"Keywords: {summary.Keywords}",
            $"Comments: {summary.Comments}",
            $"Last Author: {summary.LastAuthor}",
            $"Template: {summary.Template}",
            $"Revision Number: {summary.RevNumber}",
            $"Application Name: {summary.AppName}",
            $"Page Count: {summary.PageCount}",
            $"Word Count: {summary.WordCount}",
            $"Character Count: {summary.CharCount}",
            $"Document Security: {summary.DocSecurity}",
            $"Category: {docSummary.Category}",
            $"Company: {docSummary.Company}",
            $"Language: {docSummary.Language}"
        };

        // Write the metadata lines to the report file.
        using (var writer = new StreamWriter(reportPath))
        {
            foreach (var line in lines)
            {
                writer.WriteLine(line);
            }
        }

        // Inform the user that the report has been generated.
        Console.WriteLine($"Metadata report generated: {reportPath}");
    }
}