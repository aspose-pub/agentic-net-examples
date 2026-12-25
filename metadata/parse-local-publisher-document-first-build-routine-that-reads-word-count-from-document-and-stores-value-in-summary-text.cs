// Title: Read word count from Publisher document and write summary file
// Description: Demonstrates how to load a local Microsoft Publisher (.pub) file using Aspose.PUB, retrieve its word count, and save the result to a text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating the use of PubFactory, IPubParser, and Document classes to extract metadata such as word count. Typical use cases include generating document summaries, reporting, or batch processing of Publisher files. Developers often need to parse .pub files, access SummaryInfo properties, and export simple reports. Write a concise meta description suitable for a Google search snippet.
// Prompt: Parse a local Publisher document first. Build a routine that reads the word count from a Document and stores the value in a summary text file.
// Tags: parsing, wordcount, summary, aspose.pub, document, textfile

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a Publisher document, extracts its word count,
/// and writes the count to a summary text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output summary file paths
        string inputPath = "example.pub";
        string outputPath = "summary.txt";

        Document document;

        // Attempt to create a parser and parse the Publisher document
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

        // Retrieve the word count from the document's summary information
        int wordCount = document.SummaryInfo.WordCount;
        string content = $"Word Count: {wordCount}";

        // Write the word count to the summary text file (overwrite if exists)
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            writer.WriteLine(content);
        }

        // Inform the user that the operation completed successfully
        Console.WriteLine($"Word count written to {outputPath}");
    }
}