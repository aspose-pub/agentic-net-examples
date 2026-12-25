// Title: Modify Publisher document keywords metadata and export to text file
// Description: Demonstrates how to load a .pub file, change its Keywords metadata using Aspose.Pub's SummaryInfo, and write the updated keywords to a separate text file.
// Category-Description: This example belongs to the Aspose.PUB metadata manipulation category, showcasing the use of Document, SummaryInfo, and PubFactory classes to read and modify publication properties. Typical use cases include extracting or updating document metadata such as title, author, or keywords without altering the original publication content. Developers often need to programmatically adjust metadata for indexing, search optimization, or content management workflows.
// Prompt: Parse a local Publisher document first. Modify the Keywords metadata using the SummaryInfo class and save the updated keywords list to a text file. Apply documented SummaryInfo setters in memory only; persist the report, not an edited publication.
// Tags: metadata, text-output, summaryinfo, document, parser, aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Entry point for the example that updates Keywords metadata in a Publisher document and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Loads a .pub file, sets new keywords via SummaryInfo, and saves the keywords to a text file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input Publisher file and output text file paths
        string inputPath = "sample.pub";
        string outputPath = "keywords.txt";

        Document document;
        try
        {
            // Create a parser for the input file and parse the document
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Report missing file and exit with error code
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Update the Keywords metadata in memory
        document.SummaryInfo.SetKeywords("Updated Keywords");
        // Retrieve the updated keywords string
        string updatedKeywords = document.SummaryInfo.Keywords;

        // Write the keywords to the output text file
        File.WriteAllText(outputPath, updatedKeywords);
        // Inform the user of successful operation
        Console.WriteLine($"Keywords saved to {outputPath}");
    }
}