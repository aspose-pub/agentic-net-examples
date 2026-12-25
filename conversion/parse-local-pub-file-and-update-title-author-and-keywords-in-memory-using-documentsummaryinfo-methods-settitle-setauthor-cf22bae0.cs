// Title: Update PUB metadata and convert to TIFF using Aspose.PUB
// Description: Demonstrates parsing a PUB file, modifying its title, author, and keywords in memory, and converting the document to a TIFF image.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to work with IPubParser, Document, SummaryInfo, and IPubConverter. Typical use cases include programmatic metadata editing and format conversion of Publisher files to image formats such as TIFF. Developers often need to read, modify, and export PUB content without manual interaction.
// Prompt: Parse a local PUB file and update Title, Author, and Keywords in memory using Document.SummaryInfo methods SetTitle, SetAuthor, SetKeywords. Convert the document to TIFF using PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Tiff, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: metadata, conversion, tiff, aspose.pub, document, summaryinfo, pubparser, pubconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a PUB file, updates its metadata, and converts it to a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.pub";
        string outputPath = "output.tiff";

        try
        {
            // Create a parser for the specified PUB file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            // Update the document's metadata in memory.
            document.SummaryInfo.SetTitle("Updated Title");
            document.SummaryInfo.SetAuthor("Updated Author");
            document.SummaryInfo.SetKeywords("keyword1, keyword2");

            // Create a converter and export the document to TIFF format.
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
        }
        catch (IOException ex)
        {
            // Handle file‑related errors, such as missing input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}