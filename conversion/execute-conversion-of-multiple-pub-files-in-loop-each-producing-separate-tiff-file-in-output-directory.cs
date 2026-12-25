// Title: Convert multiple Publisher files to TIFF images in a batch
// Description: Demonstrates how to loop through several .pub documents, parse each with Aspose.Pub, and export them as individual TIFF files to a specified output folder.
// Category-Description: This example belongs to the Aspose.PUB batch conversion category, showcasing the use of PubFactory, IPubParser, Document, and IPubConverter classes. Typical scenarios include automated document processing pipelines where many Publisher files need to be converted to image formats such as TIFF for archiving or printing. Developers often need to create output directories, handle file‑by‑file conversion, and manage errors in bulk operations.
// Prompt: Execute conversion of multiple .pub files in a loop, each producing a separate TIFF file in the output directory.
// Tags: batch conversion, tiff output, aspose.pub, ipubparser, ipubconverter, document processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Sample program that converts a collection of Publisher (.pub) files to TIFF images using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Iterates over a predefined list of input files, parses each, and writes a TIFF file to the output folder.
    /// </summary>
    static void Main()
    {
        // Define the source .pub files to be processed.
        string[] inputFiles = { "input1.pub", "input2.pub", "input3.pub" };

        // Define the directory where converted TIFF files will be saved.
        string outputDir = "output";

        // Ensure the output directory exists (creates it if missing).
        Directory.CreateDirectory(outputDir);

        // Process each input file individually.
        foreach (string inputPath in inputFiles)
        {
            // Build the full path for the corresponding TIFF output file.
            string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + ".tiff");

            try
            {
                // Create a parser for the current .pub file.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                // Parse the document into Aspose.Pub's Document model.
                Document document = parser.Parse();

                // Create a converter capable of exporting to various formats.
                IPubConverter converter = PubFactory.CreatePubConverter();
                // Convert the parsed document to TIFF and save it to the output path.
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
            }
            catch (IOException ex)
            {
                // Log missing file errors and terminate the program with a non‑zero exit code.
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}