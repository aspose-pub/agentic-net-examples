// Title: Retrieve Word Count from Publisher Document and Write Report
// Description: Demonstrates loading a Microsoft Publisher (.pub) file, extracting the word count from its metadata, and saving the result to a text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use the PubFactory, IPubParser, and Document classes to access summary information such as word count. Typical use cases include generating content statistics, creating inventory reports, or integrating Publisher metadata into automated workflows. Developers working with Publisher files often need to read metadata without rendering the document.
// Prompt: Load a Publisher document, retrieve the Word Count from metadata, and record it in a text report.
// Tags: publisher,metadata,wordcount,report,aspose.pub,document-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that loads a Publisher file, reads its word count from metadata,
/// and writes the count to a simple text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output report paths
        string inputPath = "example.pub";
        string reportPath = "WordCountReport.txt";

        try
        {
            // Create a parser for the specified Publisher document
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the document to obtain a Document object
            Document document = parser.Parse();

            // Retrieve the word count from the document's summary information
            int wordCount = document.SummaryInfo.WordCount;
            // Prepare the report content
            string reportContent = $"Word Count: {wordCount}";

            // Write the report content to the output text file
            File.WriteAllText(reportPath, reportContent);
            // Inform the user that the operation succeeded
            Console.WriteLine($"Word count written to {reportPath}");
        }
        catch (IOException ex)
        {
            // Handle file access errors (e.g., missing input file)
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}