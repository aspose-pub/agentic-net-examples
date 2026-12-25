// Title: Export Publisher document metadata to JSON sidecar file
// Description: Demonstrates loading a .pub file with Aspose.PUB, extracting its summary and document summary metadata, and writing the information to a formatted JSON report.
// Category-Description: This example belongs to the Aspose.PUB metadata extraction category, showcasing how to use the Document, IPubParser, and PubFactory classes to read Publisher file properties. Typical use cases include generating side‑car reports for document management, archiving, or compliance checks. Developers often need to programmatically access metadata such as title, author, and custom properties for indexing or migration tasks.
// Prompt: Load a Publisher document, read all metadata fields, and export them to a JSON sidecar report.
// Tags: publisher,metadata,json,aspose.pub,document parsing,sidecar report

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pub;

/// <summary>
/// Demonstrates extracting metadata from a Publisher document and exporting it as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the .pub file, reads metadata, and writes a JSON report.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output JSON report paths
        string inputPath = "example.pub";
        string outputPath = "metadata.json";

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

        // Build an anonymous object containing the desired metadata sections
        var report = new
        {
            SummaryInfo = new
            {
                Title = document.SummaryInfo.Title,
                Subject = document.SummaryInfo.Subject,
                Author = document.SummaryInfo.Author,
                Keywords = document.SummaryInfo.Keywords,
                Comments = document.SummaryInfo.Comments,
                LastAuthor = document.SummaryInfo.LastAuthor,
                Template = document.SummaryInfo.Template,
                RevNumber = document.SummaryInfo.RevNumber,
                AppName = document.SummaryInfo.AppName,
                PageCount = document.SummaryInfo.PageCount,
                WordCount = document.SummaryInfo.WordCount,
                CharCount = document.SummaryInfo.CharCount,
                DocSecurity = document.SummaryInfo.DocSecurity
            },
            DocumentSummaryInfo = new
            {
                Category = document.DocumentSummaryInfo.Category,
                Company = document.DocumentSummaryInfo.Company,
                Language = document.DocumentSummaryInfo.Language
            }
        };

        // Serialize the report object to indented JSON
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(report, options);

        // Write the JSON string to the output file
        File.WriteAllText(outputPath, json);
    }
}