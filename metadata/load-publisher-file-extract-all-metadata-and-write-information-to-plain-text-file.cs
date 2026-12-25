// Title: Extract Publisher metadata to a text file
// Description: Demonstrates loading a .pub file with Aspose.PUB, reading its summary and document summary information, and writing the extracted metadata to a plain‑text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use the IPubParser, Document, SummaryInfo, and DocumentSummaryInfo classes to access metadata. Typical use cases include content indexing, document auditing, or migration where developers need to retrieve and export Publisher file properties.
// Prompt: Load a Publisher file, extract all metadata, and write the information to a plain text file.
// Tags: publisher, metadata, extraction, text file, aspose.pub, ipubparser, summaryinfo, documentsummaryinfo

using System;
using System.IO;
using System.Text;
using Aspose.Pub;

/// <summary>
/// Demonstrates extracting metadata from a Publisher (.pub) file and saving it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the Publisher document, gathers summary information, and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "example.pub";
        string outputPath = "metadata.txt";

        Document document;
        try
        {
            // Create a parser for the .pub file and parse it into a Document object.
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

        // Use StringBuilder to accumulate metadata lines.
        var sb = new StringBuilder();

        // Extract standard summary information.
        var summary = document.SummaryInfo;
        sb.AppendLine("SummaryInfo:");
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

        // Extract document summary information.
        var docSummary = document.DocumentSummaryInfo;
        sb.AppendLine("DocumentSummaryInfo:");
        sb.AppendLine($"Category: {docSummary.Category}");
        sb.AppendLine($"Company: {docSummary.Company}");
        sb.AppendLine($"Language: {docSummary.Language}");

        // Write the accumulated metadata to the output text file.
        using (var writer = new StreamWriter(outputPath))
        {
            writer.Write(sb.ToString());
        }
    }
}