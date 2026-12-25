// Title: Parse Publisher file and export character count to CSV
// Description: Demonstrates loading a Microsoft Publisher (.pub) document with Aspose.PUB, extracting its total character count, and writing the count to a CSV file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use core classes such as PubFactory, IPubParser, Document, and SummaryInfo to read metadata from Publisher files. Typical scenarios include extracting document statistics, converting content, or generating reports for batch processing. Developers working with Publisher automation often need to retrieve properties like character count, page count, or author information for analytics or migration tasks.
// Prompt: Write a program that parses a Publisher file, retrieves the character count, and saves the count to a CSV file.
// Tags: publisher, character count, csv, aspose.pub, metadata extraction

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a Publisher file, obtains the character count, and saves it to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "example.pub";
        string outputPath = "charcount.csv";

        Document document;
        try
        {
            // Create a parser for the specified Publisher file
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file and obtain a Document object
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve the total character count from the document's summary information
        int charCount = document.SummaryInfo.CharCount;

        // Write the character count to a CSV file
        using (var writer = new StreamWriter(outputPath))
        {
            writer.WriteLine("CharacterCount");
            writer.WriteLine(charCount);
        }
    }
}