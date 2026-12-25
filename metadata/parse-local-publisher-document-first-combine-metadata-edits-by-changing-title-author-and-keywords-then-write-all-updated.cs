// Title: Update Publisher Document Metadata and Generate JSON Report
// Description: Demonstrates parsing a .pub file, modifying its title, author, and keywords in memory, and writing the updated metadata to a JSON report.
// Category-Description: This example belongs to the Aspose.PUB metadata manipulation category, showcasing the use of PubFactory, IPubParser, Document, and SummaryInfo classes. Typical scenarios include extracting, editing, or reporting publication metadata without altering the original file. Developers often need to read Publisher documents, adjust metadata for cataloging, and generate reports in formats like JSON or XML.
// Prompt: Parse a local Publisher document first. Combine metadata edits by changing Title, Author, and Keywords, then write all updated fields to a JSON report. Apply documented SummaryInfo setters in memory only; persist the report, not an edited publication.
// Tags: metadata, json, aspose.pub, pubfactory, ipubparser, document, summaryinfo

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pub;

/// <summary>
/// Entry point for the example that updates Publisher metadata and creates a JSON report.
/// </summary>
class Program
{
    /// <summary>
    /// Parses a .pub file, updates its SummaryInfo fields in memory, and writes the new values to a JSON file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "sample.pub";
        string outputPath = "metadata_report.json";

        try
        {
            // Create a parser for the specified Publisher file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object
            Document document = parser.Parse();

            // Update metadata fields in memory using SummaryInfo setters
            document.SummaryInfo.SetTitle("New Title");
            document.SummaryInfo.SetAuthor("New Author");
            document.SummaryInfo.SetKeywords("keyword1, keyword2");

            // Build an anonymous object containing the updated metadata
            var report = new
            {
                Title = document.SummaryInfo.Title,
                Author = document.SummaryInfo.Author,
                Keywords = document.SummaryInfo.Keywords
            };

            // Serialize the report to formatted JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            // Write the JSON string to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Metadata report written to {outputPath}");
        }
        catch (IOException ex)
        {
            // Handle missing input file or other I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}