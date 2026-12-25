// Title: Generate a sidecar metadata report from an Aspose.PUB document
// Description: Demonstrates loading a Publisher (.pub) file, extracting its summary and document summary information, and writing those details to a plain‑text report.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use the PubFactory, IPubParser, and Document classes to read metadata such as title, author, page count, and custom properties. Typical use cases include creating searchable indexes, audit logs, or migration scripts where developers need to extract document properties without rendering the content.
// Prompt: Load a Publisher document, read metadata and counts, and generate a sidecar text report with key-value pairs.
// Tags: aspose.pub, metadata, report, sidecar, document-summary, csharp

using System;
using System.IO;
using Aspose.Pub;

namespace PubMetadataReport
{
    /// <summary>
    /// Provides a console application that extracts metadata from a Publisher document and writes it to a text file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Loads the .pub file, reads its summary information, and creates a key‑value report.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths.
            string inputPath = "example.pub";
            string outputPath = "metadata_report.txt";

            Document document;
            try
            {
                // Create a parser for the specified Publisher file and parse it into a Document object.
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

            // Retrieve standard and custom summary information from the document.
            var summary = document.SummaryInfo;
            var docSummary = document.DocumentSummaryInfo;

            // Write the extracted metadata to the output text file as key‑value pairs.
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Title: {summary.Title}");
                writer.WriteLine($"Subject: {summary.Subject}");
                writer.WriteLine($"Author: {summary.Author}");
                writer.WriteLine($"Keywords: {summary.Keywords}");
                writer.WriteLine($"Comments: {summary.Comments}");
                writer.WriteLine($"LastAuthor: {summary.LastAuthor}");
                writer.WriteLine($"Template: {summary.Template}");
                writer.WriteLine($"RevisionNumber: {summary.RevNumber}");
                writer.WriteLine($"ApplicationName: {summary.AppName}");
                writer.WriteLine($"PageCount: {summary.PageCount}");
                writer.WriteLine($"WordCount: {summary.WordCount}");
                writer.WriteLine($"CharCount: {summary.CharCount}");
                writer.WriteLine($"DocumentSecurity: {summary.DocSecurity}");
                writer.WriteLine($"Category: {docSummary.Category}");
                writer.WriteLine($"Company: {docSummary.Company}");
                writer.WriteLine($"Language: {docSummary.Language}");
            }

            // Inform the user that the report has been generated.
            Console.WriteLine($"Metadata report written to {outputPath}");
        }
    }
}