// Title: Read Publisher metadata and export to CSV
// Description: Demonstrates loading a Microsoft Publisher file, extracting its character, word, and page counts, and saving the data to a CSV file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use Aspose.Pub's Document and IPubParser classes to access summary information. Typical use cases include batch metadata extraction, reporting, and content analysis for Publisher files. Developers often need to read document statistics and export them for further processing or integration with other systems.
// Prompt: Load a Publisher document, read all metadata, and write character, word, and page counts to a CSV file.
// Tags: publisher,metadata,csv,character count,word count,page count,aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Program that extracts character, word, and page counts from a Publisher document and writes them to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the .pub file, reads summary information, and creates a CSV with the counts.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output CSV file paths
        string inputPath = "sample.pub";
        string outputCsv = "metadata.csv";

        // Variable to hold the parsed document
        Document document = null;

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
        }

        // Retrieve character, word, and page counts from the document's summary information
        int charCount = document.SummaryInfo.CharCount;
        int wordCount = document.SummaryInfo.WordCount;
        int pageCount = document.SummaryInfo.PageCount;

        // Write the counts to a CSV file
        using (var writer = new StreamWriter(outputCsv))
        {
            writer.WriteLine("CharCount,WordCount,PageCount");
            writer.WriteLine($"{charCount},{wordCount},{pageCount}");
        }

        // Notify the user that the CSV has been created
        Console.WriteLine($"Metadata written to {outputCsv}");
    }
}