// Title: Read Publisher metadata and write counts to a text file
// Description: Loads a .pub file, extracts character, word, and page counts from its summary information, and saves the data to a plain‑text file.
// Category-Description: Demonstrates basic Aspose.PUB document processing, focusing on metadata extraction. The example uses PubFactory, IPubParser, and Document classes to open a Publisher file, access its SummaryInfo properties, and retrieve common statistics such as character, word, and page counts. Typical scenarios include generating reports, validating document content, or integrating Publisher data into automated workflows. This pattern is common for developers working with Aspose.PUB to read document properties programmatically.
// Prompt: Load a Publisher document, read all metadata, and write character, word, and page counts to a text file.
// Tags: publisher,metadata,aspose.pub,character count,word count,page count,text output

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that reads metadata from a Publisher document and writes character, word, and page counts to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the .pub file, extracts summary information, and writes the counts to a file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "example.pub";
        string outputPath = "metadata.txt";

        try
        {
            // Create a parser for the Publisher file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object
            Document document = parser.Parse();

            // Retrieve character, word, and page counts from the document's summary information
            int charCount = document.SummaryInfo.CharCount;
            int wordCount = document.SummaryInfo.WordCount;
            int pageCount = document.SummaryInfo.PageCount;

            // Write the extracted counts to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Characters: {charCount}");
                writer.WriteLine($"Words: {wordCount}");
                writer.WriteLine($"Pages: {pageCount}");
            }
        }
        catch (IOException ex)
        {
            // Handle missing input file or other I/O errors
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}