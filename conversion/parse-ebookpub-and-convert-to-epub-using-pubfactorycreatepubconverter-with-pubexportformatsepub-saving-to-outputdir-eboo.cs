// Title: Convert PUB ebook to EPUB using Aspose.PUB
// Description: Demonstrates parsing a .pub file and converting it to EPUB format, saving the result to an output directory.
// Category-Description: This example belongs to the Aspose.PUB conversion category, showcasing how to use PubFactory to create a parser and a converter. Typical use cases include transforming legacy PUB ebooks to modern EPUB files for broader device compatibility. Developers often need to parse PUB documents, handle missing files, ensure output directories exist, and invoke PubFactory.CreatePubConverter with PubExportFormats to generate the desired format.
// Prompt: Parse ebook.pub and convert to EPUB using PubFactory.CreatePubConverter with PubExportFormats.Epub, saving to OutputDir/ebook.epub.
// Tags: pub, conversion, epub, aspose.pub, parser, converter, file-io

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a .pub ebook and converts it to EPUB format using Aspose.PUB.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file, ensures the output directory exists, and converts the document to EPUB.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "ebook.pub";
        string outputPath = Path.Combine("OutputDir", "ebook.epub");

        Document document;
        try
        {
            // Create a parser for the .pub file and parse it into a Document object
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing input file scenario
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a converter and convert the Document to EPUB format
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Epub);
    }
}