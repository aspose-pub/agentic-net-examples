// Title: Convert PUB files to HTML using Aspose.Pub
// Description: Demonstrates how to read .pub files from a folder, parse them with Aspose.Pub, and export each as an HTML document.
// Category-Description: This example belongs to the Aspose.PUB batch processing category, showcasing the use of PubFactory, IPubParser, Document, IPubConverter, and PubExportFormats to convert multiple PUB files to a common output format. Typical scenarios include automated publishing pipelines, content migration, and bulk format conversion where developers need to programmatically transform PUB documents to HTML or other formats.
// Prompt: Traverse InputPub directory, parse each PUB file, and convert to HTML via PubFactory.CreatePubConverter with PubExportFormats.Html, saving to HtmlOutput.
// Tags: pub,html,conversion,aspose.pub,batch,parser,converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Program that batch converts PUB files to HTML using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Scans the InputPub folder, parses each PUB file, and writes HTML output to HtmlOutput.
    /// </summary>
    static void Main()
    {
        // Define input and output directories
        string inputDir = "InputPub";
        string outputDir = "HtmlOutput";

        // Verify that the input directory exists
        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine($"Input directory not found: {inputDir}");
            Environment.Exit(1);
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Retrieve all .pub files in the input directory (non-recursive)
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputDir, "*.pub", SearchOption.TopDirectoryOnly);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error accessing input directory: {inputDir} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file
        foreach (string inputPath in pubFiles)
        {
            // Build the output HTML file path
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDir, fileNameWithoutExt + ".html");

            try
            {
                // Parse the PUB file into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document document = parser.Parse();

                // Convert the Document to HTML format
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Html);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Failed to process file: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}