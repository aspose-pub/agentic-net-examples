// Title: Retrieve Publisher document page count and generate a text report
// Description: Demonstrates loading a .pub file with Aspose.PUB, extracting the page count from the document's summary information, and writing the result to a simple text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use the PubFactory, IPubParser, and Document classes to access metadata. Typical use cases include generating inventory reports, auditing document properties, or integrating Publisher file data into automated workflows. Developers often need to read summary information such as page count, author, or creation date for reporting or validation purposes.
// Prompt: Load a Publisher document, retrieve the Page Count from metadata, and record it in a text report.
// Tags: publisher, page count, metadata, report, aspose.pub, document parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that loads a Publisher (.pub) file, reads its page count from the
/// document's summary information, and writes the value to a plain‑text report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for the input Publisher file and the output report.
        string inputPath = "example.pub";
        string reportPath = "PageCountReport.txt";

        try
        {
            // Create a parser for the specified .pub file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object.
            Document document = parser.Parse();

            // Retrieve the page count from the document's summary information.
            int pageCount = document.SummaryInfo.PageCount;

            // Write the page count to the report file (overwrites if it already exists).
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                writer.WriteLine($"Page Count: {pageCount}");
            }
        }
        catch (IOException ex)
        {
            // Handle cases where the input file cannot be accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}