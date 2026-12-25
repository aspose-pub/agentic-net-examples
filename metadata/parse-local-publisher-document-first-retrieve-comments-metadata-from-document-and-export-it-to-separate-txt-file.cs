// Title: Export Publisher Document Comments to Text File
// Description: Demonstrates how to parse a local Microsoft Publisher (.pub) file, retrieve its Comments metadata, and save it as a separate .txt file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating the use of Aspose.Pub's Document, IPubParser, and PubFactory classes to extract metadata. Typical use cases include extracting author notes, review comments, or custom annotations from Publisher files for reporting or archival purposes. Developers working with Publisher automation often need to read document properties and export them in various formats.
// Prompt: Parse a local Publisher document first. Retrieve Comments metadata from the Document and export it to a separate .txt file.
// Tags: publisher,metadata,comments,export,textfile,aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Parses a Publisher document, extracts its Comments metadata, and writes the comments to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Handles file parsing, comment extraction, and output file creation.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output text file paths.
        string inputPath = "example.pub";
        string outputPath = "comments.txt";

        Document document;
        try
        {
            // Create a parser for the specified Publisher file.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            // Parse the file into a Document object.
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve the Comments metadata from the document's SummaryInfo.
        string comments = document.SummaryInfo.Comments;
        // Write the comments to the output file; use an empty string if comments are null.
        File.WriteAllText(outputPath, comments ?? string.Empty);
        // Inform the user that the export was successful.
        Console.WriteLine($"Comments exported to {outputPath}");
    }
}