// Title: Convert PUB spreadsheets to XLS using Aspose.Pub
// Description: This example iterates through PUB files in a source folder, parses each with Aspose.Pub, and exports them to Excel 2003 XML (.xls) files.
// Category-Description: Aspose.PUB conversion examples – demonstrates how to use PubFactory to create a parser and a converter, parse PUB documents and export them to various formats such as XLS. Typical use cases include batch processing of legacy PUB spreadsheet files to modern Excel-compatible formats. Developers working with document conversion, batch automation, or migration scenarios often need to enumerate files, handle parsing errors, and write output using PubExportFormats.
// Prompt: Iterate over PUB files in SpreadsheetInput, parse each, and export to XLS via PubFactory.CreatePubConverter with PubExportFormats.Xls, saving in XlsOutput. PubExportFormats.Xls writes Excel 2003 XML serialization, not a binary workbook.
// Tags: pub, conversion, xls, batch processing, aspose.pub

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates batch conversion of PUB spreadsheet files to XLS format using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Scans the input directory for *.pub files,
    /// parses each document, and saves the converted XLS file to the output directory.
    /// </summary>
    static void Main()
    {
        // Define input and output directories.
        string inputDir = "SpreadsheetInput";
        string outputDir = "XlsOutput";

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Retrieve all PUB files from the input directory.
        string[] pubFiles;
        try
        {
            pubFiles = Directory.GetFiles(inputDir, "*.pub");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input directory not found or inaccessible: {inputDir} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Process each PUB file individually.
        foreach (string inputPath in pubFiles)
        {
            Document document;
            try
            {
                // Create a parser for the current PUB file and parse its content.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Failed to read file: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Determine the output file name and full path.
            string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".xls";
            string outputPath = Path.Combine(outputDir, outputFileName);

            // Convert the parsed document to XLS format and save it.
            IPubConverter converter = PubFactory.CreatePubConverter();
            converter.ConvertToFormat(document, outputPath, PubExportFormats.Xls);
        }
    }
}