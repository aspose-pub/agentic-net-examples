// Title: Generate Publisher Metadata Report
// Description: Loads a .pub file, extracts its metadata and document statistics, and writes them to a plain‑text sidecar report.
// Category-Description: This example demonstrates basic Aspose.PUB document processing – loading a Publisher file, accessing its SummaryInfo, DocumentSummaryInfo, and other document collections such as fonts and colors. It uses the PubFactory, IPubParser, and Document classes, which are the core API for reading .pub files. Typical scenarios include metadata extraction, content auditing, and generating auxiliary reports for publishing workflows.
// Prompt: Load a Publisher document, read metadata and counts, and generate a sidecar text report listing each field on lines.
// Tags: publisher, metadata, report, text, aspose.pub, extraction

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pub;

/// <summary>
/// Demonstrates how to read metadata from a Publisher document and write a textual report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads a .pub file, gathers metadata, and creates a sidecar report.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "sample.pub";
        string outputPath = "sample_report.txt";

        Document document;
        try
        {
            // Create a parser for the input file and parse the document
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

        // Collect lines for the report
        var lines = new List<string>();

        // ---- SummaryInfo properties ----
        var si = document.SummaryInfo;
        lines.Add($"Title: {si.Title ?? string.Empty}");
        lines.Add($"Subject: {si.Subject ?? string.Empty}");
        lines.Add($"Author: {si.Author ?? string.Empty}");
        lines.Add($"Keywords: {si.Keywords ?? string.Empty}");
        lines.Add($"Comments: {si.Comments ?? string.Empty}");
        lines.Add($"LastAuthor: {si.LastAuthor ?? string.Empty}");
        lines.Add($"Template: {si.Template ?? string.Empty}");
        lines.Add($"RevNumber: {si.RevNumber ?? string.Empty}");
        lines.Add($"AppName: {si.AppName ?? string.Empty}");
        lines.Add($"PageCount: {si.PageCount}");
        lines.Add($"WordCount: {si.WordCount}");
        lines.Add($"CharCount: {si.CharCount}");
        lines.Add($"DocSecurity: {si.DocSecurity}");

        // ---- DocumentSummaryInfo properties ----
        var dsi = document.DocumentSummaryInfo;
        lines.Add($"Category: {dsi.Category ?? string.Empty}");
        lines.Add($"Company: {dsi.Company ?? string.Empty}");
        lines.Add($"Language: {dsi.Language ?? string.Empty}");

        // ---- Additional document counts and collections ----
        lines.Add($"FieldCount: {document.FieldCount}");
        lines.Add($"FontNames: {(document.FontNames != null ? string.Join(", ", document.FontNames) : string.Empty)}");
        lines.Add($"Colors: {(document.Colors != null ? string.Join(", ", document.Colors.Select(c => c.ToString())) : string.Empty)}");

        // Write the collected lines to the output text file
        using (StreamWriter writer = new StreamWriter(outputPath))
        {
            foreach (var line in lines)
            {
                writer.WriteLine(line);
            }
        }

        // Inform the user that the report has been generated
        Console.WriteLine($"Metadata report generated at: {outputPath}");
    }
}