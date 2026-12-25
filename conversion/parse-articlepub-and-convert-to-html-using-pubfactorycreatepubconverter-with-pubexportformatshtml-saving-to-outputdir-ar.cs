// Title: Convert PUB document to HTML using Aspose.Pub
// Description: Demonstrates parsing a .pub file and exporting it as HTML with Aspose.Pub's PubFactory.
// Category-Description: This example belongs to the Aspose.PUB conversion category, showing how to use IPubParser, Document, and IPubConverter to transform Publisher files into web-friendly formats. Typical use cases include generating HTML previews of .pub documents for online viewing or further processing. Developers often need to parse, convert, and manage output directories when integrating PUB handling into automated workflows.
// Prompt: Parse article.pub and convert to HTML using PubFactory.CreatePubConverter with PubExportFormats.Html, saving to OutputDir/article.html.
// Tags: pub conversion html aspnet aspose.pub parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that parses a .pub file and converts it to HTML using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses the input PUB file, ensures the output directory exists, and converts the document to HTML.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the input PUB file and the desired HTML output path.
        string inputPath = "article.pub";
        string outputPath = Path.Combine("OutputDir", "article.html");

        // Ensure the output directory exists before attempting to write the file.
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        Document document;
        try
        {
            // Create a parser for the input file and parse it into a Document object.
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle the case where the input file cannot be found or accessed.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Create a converter and export the parsed document to HTML format.
        IPubConverter converter = PubFactory.CreatePubConverter();
        converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);
    }
}