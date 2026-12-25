// Title: Extract page count from a Publisher file and save to a text file
// Description: Demonstrates how to load a Microsoft Publisher (.pub) document using Aspose.PUB, retrieve its page count, and write that number to a plain text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing metadata extraction. It uses core API classes such as PubFactory, IPubParser, and Document to access summary information like page count. Developers often need to programmatically read Publisher file properties for reporting, batch processing, or conversion workflows.
// Prompt: Create a utility that parses a Publisher file, extracts the page count, and writes the count to a numeric text file.
// Tags: publisher, pagecount, file-io, aspose.pub, metadata

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Utility program that reads a Publisher file, obtains its page count,
/// and writes the count to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input Publisher file and the output text file paths.
        string inputPath = "sample.pub";
        string outputPath = "pagecount.txt";

        Document document;
        try
        {
            // Create a parser for the specified Publisher file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file to obtain a Document object.
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve the page count from the document's summary information.
        int pageCount = document.SummaryInfo.PageCount;

        // Write the page count as a numeric value to the output text file.
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            writer.Write(pageCount);
        }
    }
}