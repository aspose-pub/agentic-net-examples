// Title: Extract Publisher Document Metadata to Text File
// Description: Demonstrates how to parse a local Microsoft Publisher (.pub) file using Aspose.PUB and write its metadata into a structured plain‑text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use the PubFactory, IPubParser, and Document classes to read Publisher files. Typical use cases include extracting document properties for indexing, reporting, or migration. Developers working with Publisher automation often need to retrieve SummaryInfo and DocumentSummaryInfo for downstream processing or compliance checks.
/// Prompt: Parse a local Publisher document first. Create a helper function that takes a Document and writes its metadata to a structured text file.
/// Tags: parse,metadata,output,text,aspose.pub,document,summaryinfo,documentsummaryinfo

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Provides an example of parsing a Publisher file and exporting its metadata to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Writes the metadata of the specified <see cref="Document"/> to a text file at <paramref name="outputPath"/>.
    /// </summary>
    /// <param name="document">The Publisher document whose metadata will be written.</param>
    /// <param name="outputPath">The file path where the metadata text will be saved.</param>
    static void WriteMetadata(Document document, string outputPath)
    {
        // Open a StreamWriter inside a using block to ensure proper disposal.
        using (var writer = new StreamWriter(outputPath))
        {
            // Write SummaryInfo properties.
            writer.WriteLine("Title: " + (document.SummaryInfo.Title ?? string.Empty));
            writer.WriteLine("Subject: " + (document.SummaryInfo.Subject ?? string.Empty));
            writer.WriteLine("Author: " + (document.SummaryInfo.Author ?? string.Empty));
            writer.WriteLine("Keywords: " + (document.SummaryInfo.Keywords ?? string.Empty));
            writer.WriteLine("Comments: " + (document.SummaryInfo.Comments ?? string.Empty));
            writer.WriteLine("LastAuthor: " + (document.SummaryInfo.LastAuthor ?? string.Empty));
            writer.WriteLine("Template: " + (document.SummaryInfo.Template ?? string.Empty));
            writer.WriteLine("RevNumber: " + (document.SummaryInfo.RevNumber ?? string.Empty));
            writer.WriteLine("AppName: " + (document.SummaryInfo.AppName ?? string.Empty));
            writer.WriteLine("PageCount: " + document.SummaryInfo.PageCount);
            writer.WriteLine("WordCount: " + document.SummaryInfo.WordCount);
            writer.WriteLine("CharCount: " + document.SummaryInfo.CharCount);
            writer.WriteLine("DocSecurity: " + document.SummaryInfo.DocSecurity);

            // Write DocumentSummaryInfo properties.
            writer.WriteLine("Category: " + (document.DocumentSummaryInfo.Category ?? string.Empty));
            writer.WriteLine("Company: " + (document.DocumentSummaryInfo.Company ?? string.Empty));
            writer.WriteLine("Language: " + (document.DocumentSummaryInfo.Language ?? string.Empty));
        }
    }

    /// <summary>
    /// Entry point of the program. Parses a Publisher file and exports its metadata.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input Publisher file and output metadata text file paths.
        string inputPath = "example.pub";
        string outputPath = "metadata.txt";

        try
        {
            // Create a parser for the specified file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Export the document's metadata to the output text file.
            WriteMetadata(document, outputPath);
            Console.WriteLine("Metadata written to " + outputPath);
        }
        catch (IOException ex)
        {
            // Handle file‑related errors, such as missing input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}