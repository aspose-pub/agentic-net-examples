// Title: Retrieve Character Count from Publisher Document and Write Text Report
// Description: Demonstrates loading a Microsoft Publisher (.pub) file with Aspose.PUB, extracting the character count from its summary metadata, and saving the value to a plain‑text report file.
// Category-Description: Aspose.PUB examples for extracting document metadata. Shows how to use PubFactory, IPubParser, and Document.SummaryInfo to access properties such as character count, word count, and author. Typical use cases include generating summary reports, indexing documents, or validating content in publishing workflows.
// Prompt: Load a Publisher document, retrieve the Character Count from metadata, and record it in a text report.
// Tags: load,metadata,report,text,aspose.pub,document,summaryinfo

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Provides an example that loads a Publisher file, reads its character count metadata,
/// and writes a simple text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output report paths.
        string inputPath = "example.pub";
        string reportPath = "CharacterCountReport.txt";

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

        // Retrieve the character count from the document's summary information.
        int charCount = document.SummaryInfo.CharCount;

        // Prepare the report content.
        string reportContent = $"Character Count: {charCount}";
        try
        {
            // Write the report to a text file.
            File.WriteAllText(reportPath, reportContent);
            Console.WriteLine($"Report written to {reportPath}");
        }
        catch (Exception ex)
        {
            // Handle any errors that occur while writing the report.
            Console.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}