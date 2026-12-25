// Title: Convert PUB files to DOCX using Aspose.Pub
// Description: Demonstrates how to iterate through PUB files in a folder, parse each with Aspose.Pub, and convert them to DOCX format.
// Category-Description: This example belongs to the Aspose.PUB batch conversion category, showcasing the use of PubFactory, IPubParser, IPubConverter, and PubExportFormats to transform multiple PUB documents into DOCX. Typical scenarios include document migration, automated publishing pipelines, and bulk format conversion where developers need to process many files efficiently.
// Prompt: Loop through PUB files in DocsFolder, parse each, and convert to DOCX using PubFactory.CreatePubConverter with PubExportFormats.Docx, saving to DocsFolderConverted.
// Tags: pub, conversion, docx, batch, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that converts all PUB files in a source directory to DOCX files
/// in a destination directory using Aspose.Pub APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs folder validation, enumerates PUB files,
    /// parses each file, and converts it to DOCX format.
    /// </summary>
    static void Main()
    {
        // Define input and output folders
        string inputFolder = "DocsFolder";
        string outputFolder = "DocsFolderConverted";

        // Verify that the input folder exists; exit if it does not
        if (!Directory.Exists(inputFolder))
        {
            Console.WriteLine($"Input folder not found: {inputFolder}");
            Environment.Exit(1);
        }

        // Ensure the output folder exists (creates it if necessary)
        Directory.CreateDirectory(outputFolder);

        // Retrieve all PUB files in the input folder (non-recursive)
        string[] pubFiles = Directory.GetFiles(inputFolder, "*.pub", SearchOption.TopDirectoryOnly);

        // Process each PUB file individually
        foreach (string inputPath in pubFiles)
        {
            // Build the output file path with a .docx extension
            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputFolder, fileName + ".docx");

            try
            {
                // Create a parser for the current PUB file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document document = parser.Parse();

                // Create a converter and convert the Document to DOCX format
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Docx);
            }
            catch (IOException ex)
            {
                // Log any I/O errors and terminate the program
                Console.WriteLine($"Error processing file: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}