// Title: Set Publisher document author and generate a text report
// Description: Demonstrates parsing a local .pub file, updating its SummaryInfo author property, and writing the new author value to a text file.
// Category-Description: This example belongs to the Aspose.PUB document manipulation category, showcasing how to use PubFactory, IPubParser, and Document classes to read, modify, and extract metadata. Typical use cases include batch updating document properties or generating reports for publishing workflows. Developers often need to programmatically adjust author information and export it for auditing or documentation purposes.
// Prompt: Parse a local Publisher document, call Document.SummaryInfo.SetAuthor, and save the updated in-memory author value to a text report.
// Tags: publisher, metadata, author, summaryinfo, report, aspose.pub, csharp

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates updating the author metadata of a Publisher document and writing it to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the .pub file, sets a new author, and writes the author to a text report.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Path to the source Publisher document
        string inputPath = "document.pub";

        // Path where the author report will be saved
        string reportPath = "author_report.txt";

        try
        {
            // Create a parser for the specified file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Define the new author name and update the document's SummaryInfo
            string newAuthor = "John Doe";
            document.SummaryInfo.SetAuthor(newAuthor);

            // Prepare the report content using the updated author value
            string reportContent = $"Author: {document.SummaryInfo.Author}";

            // Write the report to the designated file
            File.WriteAllText(reportPath, reportContent);
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be accessed
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}