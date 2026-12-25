// Title: Extract Publisher metadata to text reports
// Description: Demonstrates reading Publisher (.pub) files, parsing their document metadata, and writing each file's details to a separate text report.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing the use of PubFactory, IPubParser, and Document classes to access summary and document summary information. Typical use cases include batch extraction of metadata for cataloging, compliance, or migration tasks. Developers often need to enumerate files, parse them, and export properties to readable formats.
// Prompt: Read a list of local Publisher filenames, parse each publication, and write its documented metadata to an individual text report.
// Tags: publisher,metadata,export,text,aspose.pub,parsing,batch

using System;
using System.IO;
using System.Text;
using Aspose.Pub;

/// <summary>
/// Program that reads a list of Publisher files, extracts their metadata, and writes each report to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Iterates over predefined Publisher filenames, parses each file, and generates a metadata report.
    /// </summary>
    static void Main()
    {
        // Define the list of Publisher files to process.
        string[] pubFiles = { "sample1.pub", "sample2.pub" };

        // Process each file individually.
        foreach (string inputPath in pubFiles)
        {
            Document document;

            // Attempt to create a parser and parse the publication.
            try
            {
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Report missing or inaccessible input file and terminate the program.
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Build a string containing all relevant metadata.
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"File: {inputPath}");
            sb.AppendLine($"Title: {document.SummaryInfo.Title}");
            sb.AppendLine($"Subject: {document.SummaryInfo.Subject}");
            sb.AppendLine($"Author: {document.SummaryInfo.Author}");
            sb.AppendLine($"Keywords: {document.SummaryInfo.Keywords}");
            sb.AppendLine($"Comments: {document.SummaryInfo.Comments}");
            sb.AppendLine($"Last Author: {document.SummaryInfo.LastAuthor}");
            sb.AppendLine($"Template: {document.SummaryInfo.Template}");
            sb.AppendLine($"Revision Number: {document.SummaryInfo.RevNumber}");
            sb.AppendLine($"Application Name: {document.SummaryInfo.AppName}");
            sb.AppendLine($"Page Count: {document.SummaryInfo.PageCount}");
            sb.AppendLine($"Word Count: {document.SummaryInfo.WordCount}");
            sb.AppendLine($"Character Count: {document.SummaryInfo.CharCount}");
            sb.AppendLine($"Document Security: {document.SummaryInfo.DocSecurity}");
            sb.AppendLine($"Category: {document.DocumentSummaryInfo.Category}");
            sb.AppendLine($"Company: {document.DocumentSummaryInfo.Company}");
            sb.AppendLine($"Language: {document.DocumentSummaryInfo.Language}");

            // Determine the output text file path (same name with .txt extension).
            string outputPath = Path.ChangeExtension(inputPath, ".txt");

            // Write the metadata report to the output file.
            try
            {
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    writer.Write(sb.ToString());
                }
            }
            catch (IOException ex)
            {
                // Report any errors that occur while writing the report.
                Console.WriteLine($"Failed to write report for {inputPath}: {ex.Message}");
            }
        }
    }
}