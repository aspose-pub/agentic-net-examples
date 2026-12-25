// Title: Adjust Publisher Last Author Metadata and Export to CSV
// Description: Demonstrates how to parse a Microsoft Publisher file, modify the Last Author metadata in memory, and write the updated value to a CSV report.
// Category-Description: This example belongs to the Aspose.PUB metadata manipulation category, showcasing the use of Document.SummaryInfo setters and the PubFactory parser. Typical use cases include extracting or updating document properties without altering the original publication, useful for reporting or batch processing scenarios. Developers often need to read, modify, and export metadata such as author, title, or creation date for analytics or compliance purposes.
// Prompt: Parse a local Publisher document first. Adjust the Last Author metadata value and export the updated value to a CSV file. Apply documented SummaryInfo setters in memory only; persist the report, not an edited publication.
// Tags: metadata, csv, summaryinfo, aspose.pub, parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates parsing a Publisher document, updating its Last Author metadata, and exporting the result to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs parsing, metadata update, and CSV export.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output CSV file paths
        string inputPath = "example.pub";
        string outputCsv = "metadata_report.csv";
        Document document;

        // Parse the Publisher document using the Aspose.PUB parser
        try
        {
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

        // Adjust the Last Author metadata in memory
        document.SummaryInfo.SetLastAuthor("Updated Author");

        // Prepare CSV content: header and a single line with the updated value
        string csvHeader = "Property,Value";
        string csvLine = $"LastAuthor,{document.SummaryInfo.LastAuthor}";

        // Write the CSV report to the specified file
        using (var writer = new StreamWriter(outputCsv, false))
        {
            writer.WriteLine(csvHeader);
            writer.WriteLine(csvLine);
        }

        // Inform the user that the report has been generated
        Console.WriteLine($"Metadata report written to {outputCsv}");
    }
}