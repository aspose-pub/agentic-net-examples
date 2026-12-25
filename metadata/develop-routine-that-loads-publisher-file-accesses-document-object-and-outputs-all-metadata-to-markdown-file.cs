// Title: Extract Publisher Document Metadata to Markdown
// Description: Loads a .pub file using Aspose.PUB, reads its SummaryInfo and DocumentSummaryInfo, and writes the metadata into a markdown file.
// Category-Description: This example demonstrates basic Aspose.PUB file handling—parsing a Publisher document, accessing its Document object, and extracting metadata. It showcases the Document, SummaryInfo, and DocumentSummaryInfo classes, which are commonly used for reporting, content analysis, or migration tasks in publishing workflows. Developers often need to programmatically read or export document properties for documentation, indexing, or compliance purposes.
// Prompt: Develop a routine that loads a Publisher file, accesses the Document object, and outputs all metadata to a markdown file.
// Tags: publisher, metadata, markdown, aspose.pub, document, summaryinfo, docsummaryinfo, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates loading a Publisher file, extracting its metadata, and writing it to a markdown file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input Publisher file and the output markdown file paths.
        string inputPath = "example.pub";
        string outputPath = "metadata.md";

        Document document;
        try
        {
            // Create a parser for the specified .pub file and parse it into a Document object.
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

        // Retrieve the standard and document-specific summary information.
        SummaryInfo summary = document.SummaryInfo;
        DocSummaryInfo docSummary = document.DocumentSummaryInfo;

        // Write the extracted metadata to a markdown file.
        using (var writer = new StreamWriter(outputPath))
        {
            writer.WriteLine("# Publisher Document Metadata");
            writer.WriteLine();

            writer.WriteLine("## SummaryInfo");
            writer.WriteLine($"- Title: {summary.Title}");
            writer.WriteLine($"- Subject: {summary.Subject}");
            writer.WriteLine($"- Author: {summary.Author}");
            writer.WriteLine($"- Keywords: {summary.Keywords}");
            writer.WriteLine($"- Comments: {summary.Comments}");
            writer.WriteLine($"- Last Author: {summary.LastAuthor}");
            writer.WriteLine($"- Template: {summary.Template}");
            writer.WriteLine($"- Revision Number: {summary.RevNumber}");
            writer.WriteLine($"- Application Name: {summary.AppName}");
            writer.WriteLine($"- Page Count: {summary.PageCount}");
            writer.WriteLine($"- Word Count: {summary.WordCount}");
            writer.WriteLine($"- Character Count: {summary.CharCount}");
            writer.WriteLine($"- Document Security: {summary.DocSecurity}");
            writer.WriteLine();

            writer.WriteLine("## DocumentSummaryInfo");
            writer.WriteLine($"- Category: {docSummary.Category}");
            writer.WriteLine($"- Company: {docSummary.Company}");
            writer.WriteLine($"- Language: {docSummary.Language}");
        }
    }
}