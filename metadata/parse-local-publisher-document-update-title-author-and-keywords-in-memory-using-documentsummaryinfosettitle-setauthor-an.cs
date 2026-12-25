// Title: Update Publisher Document Metadata and Generate Report
// Description: Demonstrates how to parse a Microsoft Publisher file, modify its title, author, and keywords, and write the updated metadata to a text report.
// Category-Description: This example belongs to the Aspose.PUB document manipulation category, showcasing the use of IPubParser, Document, and SummaryInfo classes to read and edit Publisher file properties. Typical use cases include batch metadata updates, content indexing, and generating summary reports for document management systems. Developers often need to extract, modify, and export metadata programmatically, and this snippet illustrates those common tasks.
// Prompt: Parse a local Publisher document, update Title, Author, and Keywords in memory using Document.SummaryInfo.SetTitle, SetAuthor, and SetKeywords, and save their updated values to a combined text report.
// Tags: metadata, publisher, aspose.pub, summaryinfo, text report

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a Publisher document, updates its summary information,
/// and writes the new metadata to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output report paths.
        string inputPath = "example.pub";
        string reportPath = "metadata_report.txt";

        try
        {
            // Create a parser for the specified Publisher file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object.
            Document document = parser.Parse();

            // Prepare new summary information.
            var newInfo = new SummaryInfo();
            newInfo.SetTitle("Updated Title");
            newInfo.SetAuthor("Updated Author");
            newInfo.SetKeywords("keyword1, keyword2, keyword3");

            // Apply the new summary information to the document.
            document.SetSummaryInfo(newInfo);

            // Build a report string containing the updated metadata.
            string report = $"Title: {document.SummaryInfo.Title}{Environment.NewLine}" +
                            $"Author: {document.SummaryInfo.Author}{Environment.NewLine}" +
                            $"Keywords: {document.SummaryInfo.Keywords}{Environment.NewLine}";

            // Write the report to the specified file.
            File.WriteAllText(reportPath, report);
        }
        catch (IOException ex)
        {
            // Handle file access errors (e.g., missing input file).
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}