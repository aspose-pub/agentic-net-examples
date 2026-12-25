// Title: Extract Publisher Document Statistics and Write Summary
// Description: Demonstrates how to load a Microsoft Publisher file, retrieve its character, word, and page counts, and save these metrics to a text summary file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing core API classes such as PubFactory, IPubParser, and Document. Typical use cases include content analysis, reporting, and automated metadata extraction from Publisher files. Developers working with publishing workflows often need to programmatically obtain document statistics for indexing, auditing, or generating summary reports.
// Prompt: Parse a local Publisher document first. Retrieve character count, word count, and page count from the Document and write these statistics to a summary text file.
// Tags: publisher,document,statistics,aspose.pub,summary,txt,parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Sample program that parses a Publisher file, extracts basic statistics,
/// and writes them to a plain‑text summary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output summary file paths.
        string inputPath = "example.pub";
        string outputPath = "summary.txt";

        Document document;

        // Attempt to create a parser for the input file and parse the document.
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

        // Retrieve document statistics from the parsed Document object.
        int charCount = document.SummaryInfo.CharCount;
        int wordCount = document.SummaryInfo.WordCount;
        int pageCount = document.SummaryInfo.PageCount;

        // Write the extracted statistics to the summary text file.
        using (StreamWriter writer = new StreamWriter(outputPath))
        {
            writer.WriteLine($"Characters: {charCount}");
            writer.WriteLine($"Words: {wordCount}");
            writer.WriteLine($"Pages: {pageCount}");
        }
    }
}