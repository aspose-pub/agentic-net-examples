// Title: Parse PUB, Update Author, Convert to TIFF
// Description: Demonstrates loading a PUB file, modifying its author metadata in memory, and exporting the document as a TIFF image.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use core API classes such as Document, SummaryInfo, IPubParser, IPubConverter, and PubFactory. Typical use cases include reading Publisher files, adjusting metadata like author or title, and converting content to other formats (e.g., images, PDFs). Developers often need to manipulate metadata without persisting changes to the original file and then export the visual representation.
// Prompt: Parse a local PUB file and update Author in memory using Document.SummaryInfo methods SetAuthor. Convert the document to TIFF using PubFactory.CreatePubConverter and ConvertToFormat with PubExportFormats.Tiff, saving the output stream to a file. Do not assume in-memory metadata changes are embedded in the exported result.
// Tags: pub parsing, metadata, tiff conversion, aspose.pub, document summaryinfo, pubconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a PUB file, updates its author metadata in memory,
/// and converts the document to a TIFF image using Aspose.PUB APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "input.pub";
        string outputPath = "output.tiff";

        Document document;

        // Parse the PUB file into a Document object.
        try
        {
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Update the author metadata in memory (does not affect the source file).
        document.SummaryInfo.SetAuthor("New Author");

        // Convert the document to TIFF format and save to the specified output path.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
    }
}